// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductsService } from "./../../service-proxies/products/products-service";
import { Component, OnInit } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { finalize } from 'rxjs';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { ProductDto } from './../../service-proxies/models/api/services/products/product-dto';

@IntentMerge()
@Component({
  selector: 'app-product-edit-page',
  standalone: true,
  templateUrl: 'product-edit-page.component.html',
  styleUrls: ['product-edit-page.component.scss'],
  imports: [CommonModule, FormsModule],
})
export class ProductEditPageComponent implements OnInit {
  serviceErrors = {
    loadProductError: null as string | null,
    saveProductError: null as string | null
  };
  isLoading = false;
  id: string = '';
  productByIdModels: ProductDto | null = null;

  // @IntentMerge
  constructor(private route: ActivatedRoute, private router: Router, private readonly productsService: ProductsService) {
  }

  @IntentMerge()
  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      throw new Error("Expected 'id' not supplied");
    }
    this.id = id;
    this.loadProduct();
  }

  @IntentIgnoreBody()
  loadProduct(): void {
    this.serviceErrors.loadProductError = null;
    this.isLoading = true;

    this.productsService.getProductById(this.id)
      .pipe(
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe({
        next: (data) => {
          this.productByIdModels = data;
        },
        error: (err) => {
          const message = err?.error?.message || err.message || 'Unknown error';
          this.serviceErrors.loadProductError = `Failed to call service: ${message}`;

          console.error('Failed to call service:', err);
        }
      });
  }

  save(form: NgForm): void {
    if (this.isLoading || form.invalid || !this.productByIdModels) {
      form.control.markAllAsTouched();
      return;
    }
    this.saveProduct();
  }

  navigateToProductDetailsPage(id: string): void {
    this.router.navigate(['/products', id, 'view']);
  }

  navigateToProductListPage(): void {
    this.router.navigate(['/products']);
  }

  @IntentIgnoreBody()
  saveProduct(): void {
    if (!this.productByIdModels) {
      return;
    }
    this.serviceErrors.saveProductError = null;
    this.isLoading = true;

    this.productsService.updateProduct({
      id: this.id,
      name: this.productByIdModels.name,
      description: this.productByIdModels.description,
      sku: this.productByIdModels.sku,
      price: this.productByIdModels.price,
      stockQuantity: this.productByIdModels.stockQuantity
    })
      .pipe(
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe({
        next: () => {
          this.navigateToProductListPage();
        },
        error: (err) => {
          const message = err?.error?.message || err.message || 'Unknown error';
          this.serviceErrors.saveProductError = `Failed to call service: ${message}`;

          console.error('Failed to call service:', err);
        }
      });
  }
}