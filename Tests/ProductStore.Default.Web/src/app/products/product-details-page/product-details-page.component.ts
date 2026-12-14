// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductsService } from "./../../service-proxies/products/products-service";
import { Component, OnInit } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { finalize } from 'rxjs';
import { CommonModule } from '@angular/common';
import { ProductDto } from './../../service-proxies/models/api/services/products/product-dto';

@IntentMerge()
@Component({
  selector: 'app-product-details-page',
  standalone: true,
  templateUrl: 'product-details-page.component.html',
  styleUrls: ['product-details-page.component.scss'],
  imports: [CommonModule],
})
export class ProductDetailsPageComponent implements OnInit {
  serviceErrors = {
    loadProductError: null as string | null,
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

  navigateToProductEditPage(id: string): void {
    this.router.navigate(['/products', id, 'edit']);
  }

  navigateToProductListPage(): void {
    this.router.navigate(['/products']);
  }
}