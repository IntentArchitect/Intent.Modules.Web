// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductsService } from "./../../service-proxies/products/products-service";
import { Component, OnInit } from "@angular/core";
import { Router } from "@angular/router";
import { finalize } from 'rxjs';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PagedResult } from './../../service-proxies/models/paged-result';
import { ProductDto } from './../../service-proxies/models/api/services/products/product-dto';
import { ConfirmDeleteProductDialogComponent } from './../confirm-delete-product-dialog/confirm-delete-product-dialog.component';

@IntentMerge()
@Component({
  selector: 'app-product-list-page',
  standalone: true,
  templateUrl: 'product-list-page.component.html',
  styleUrls: ['product-list-page.component.scss'],
  imports: [CommonModule, FormsModule, ConfirmDeleteProductDialogComponent],
})
export class ProductListPageComponent implements OnInit {
  serviceErrors = {
    loadProductsError: null as string | null,
    deleteProductError: null as string | null
  };
  isLoading = false;
  productsModels: PagedResult<ProductDto> | null = null;

  searchText: string | null = '';
  pageSize = 10;
  pageIndex = 0;

  pendingDeleteName: string | null = null;
  private resolvePendingDelete: ((confirmed: boolean) => void) | null = null;

  get data(): ProductDto[] {
    return this.productsModels?.data ?? [];
  }

  get pageCount(): number {
    return Math.max(this.productsModels?.pageCount ?? 1, 1);
  }

  // @IntentMerge
  constructor(private router: Router, private readonly productsService: ProductsService) {
  }

  @IntentMerge()
  ngOnInit(): void {
    this.loadProducts();
  }

  @IntentIgnoreBody()
  deleteProduct(id: string, name: string): void {
    this.confirmDelete(name).then(confirmed => {
      if (!confirmed) {
        return;
      }

      this.serviceErrors.deleteProductError = null;
      this.isLoading = true;

      this.productsService.deleteProduct(id)
        .pipe(
          finalize(() => {
            this.isLoading = false;
          })
        )
        .subscribe({
          next: () => {
            if (this.data.length === 1 && this.pageIndex > 0) {
              this.pageIndex--;
            }
            this.loadProducts();
          },
          error: (err) => {
            const message = err?.error?.message || err.message || 'Unknown error';
            this.serviceErrors.deleteProductError = `Failed to call service: ${message}`;

            console.error('Failed to call service:', err);
          }
        });
    });
  }

  @IntentIgnoreBody()
  loadProducts(): void {
    this.serviceErrors.loadProductsError = null;
    this.isLoading = true;

    const searchText = this.searchText && this.searchText.trim().length > 0 ? this.searchText.trim() : null;

    this.productsService.getProducts({
      searchText: searchText,
      pageNo: this.pageIndex + 1,
      pageSize: this.pageSize
    })
      .pipe(
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe({
        next: (data) => {
          this.productsModels = data;
        },
        error: (err) => {
          const message = err?.error?.message || err.message || 'Unknown error';
          this.serviceErrors.loadProductsError = `Failed to call service: ${message}`;

          console.error('Failed to call service:', err);
        }
      });
  }

  onSearch(): void {
    this.pageIndex = 0;
    this.loadProducts();
  }

  goToPage(pageIndex: number): void {
    if (pageIndex < 0 || pageIndex >= this.pageCount) {
      return;
    }
    this.pageIndex = pageIndex;
    this.loadProducts();
  }

  onDeleteConfirmed(): void {
    this.closeDeleteDialog(true);
  }

  onDeleteCancelled(): void {
    this.closeDeleteDialog(false);
  }

  private confirmDelete(name: string): Promise<boolean> {
    this.pendingDeleteName = name;
    return new Promise<boolean>(resolve => {
      this.resolvePendingDelete = resolve;
    });
  }

  private closeDeleteDialog(confirmed: boolean): void {
    const resolve = this.resolvePendingDelete;
    this.pendingDeleteName = null;
    this.resolvePendingDelete = null;
    resolve?.(confirmed);
  }

  navigateToProductAddPage(): void {
    this.router.navigate(['/products', 'add']);
  }

  navigateToProductDetailsPage(id: string): void {
    this.router.navigate(['/products', id, 'view']);
  }

  navigateToProductEditPage(id: string): void {
    this.router.navigate(['/products', id, 'edit']);
  }
}