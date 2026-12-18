// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit, inject } from "@angular/core";
import { ProductDto } from "./../../service-proxies/models/dot-net-back-end-service/services/products/product-dto";
import { ProductsService } from "./../../service-proxies/products/products-service";
import { Observable } from "rxjs";
import { Router } from "@angular/router";
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDeleteDialogComponent } from './../confirm-delete-dialog/confirm-delete-dialog.component';

@IntentMerge()
@Component({
  selector: 'app-products-admin-page',
  standalone: true,
  templateUrl: 'products-admin-page.component.html',
  styleUrls: ['products-admin-page.component.scss'],
})
export class ProductsAdminPageComponent implements OnInit {
  private readonly matDialog: MatDialog = inject(MatDialog);
  // @IntentMerge
  constructor(private router: Router, private readonly productsService: ProductsService) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  @IntentMerge()
  confirmDelete(productId: string): void {
    this.matDialog.open(ConfirmDeleteDialogComponent, { data: { productId: productId } });
  }

  @IntentMerge()
  goHome(): void {
    this.router.navigate(['/']);
  }

  @IntentMerge()
  loadProducts(): Observable<ProductDto[]> {
    return this.productsService.getProducts();
  }
}