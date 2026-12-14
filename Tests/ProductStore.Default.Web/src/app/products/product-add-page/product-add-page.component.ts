// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductsService } from "./../../service-proxies/products/products-service";
import { Component, OnInit } from "@angular/core";
import { Router } from "@angular/router";
import { finalize } from 'rxjs';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

interface CreateProductModel {
  name: string;
  description: string | null;
  sku: string;
  price: number | null;
  stockQuantity: number | null;
}

@IntentMerge()
@Component({
  selector: 'app-product-add-page',
  standalone: true,
  templateUrl: 'product-add-page.component.html',
  styleUrls: ['product-add-page.component.scss'],
  imports: [CommonModule, FormsModule],
})
export class ProductAddPageComponent implements OnInit {
  serviceErrors = {
    createProductError: null as string | null,
  };
  isLoading = false;
  model: CreateProductModel = {
    name: '',
    description: null,
    sku: '',
    price: null,
    stockQuantity: 0
  };

  // @IntentMerge
  constructor(private router: Router, private readonly productsService: ProductsService) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  save(form: NgForm): void {
    if (this.isLoading || form.invalid) {
      form.control.markAllAsTouched();
      return;
    }
    this.createProduct();
  }

  @IntentIgnoreBody()
  createProduct(): void {
    this.serviceErrors.createProductError = null;
    this.isLoading = true;

    this.productsService.createProduct({
      name: this.model.name,
      description: this.model.description,
      sku: this.model.sku,
      price: this.model.price!,
      stockQuantity: this.model.stockQuantity!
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
          this.serviceErrors.createProductError = `Failed to call service: ${message}`;

          console.error('Failed to call service:', err);
        }
      });
  }

  navigateToProductListPage(): void {
    this.router.navigate(['/products']);
  }
}