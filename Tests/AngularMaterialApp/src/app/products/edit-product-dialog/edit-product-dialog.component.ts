// @IntentMergeFile()
import { Inject, Component, OnInit } from '@angular/core';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductsService } from "./../../service-proxies/products/products-service";
import { finalize } from "rxjs";
import { Router } from "@angular/router";

@IntentMerge()
@Component({
  selector: 'app-edit-product-dialog',
  standalone: true,
  templateUrl: 'edit-product-dialog.component.html',
  styleUrls: ['edit-product-dialog.component.scss'],
})
export class EditProductDialogComponent implements OnInit {
  serviceErrors = {
    saveError: null as string | null,
  };
  isLoading = false;
  productId: string = '';

  // @IntentMerge
  constructor(private readonly productsService: ProductsService,
    private router: Router,
    @Inject(MAT_DIALOG_DATA) public data: { productId: string },
    private dialogRef: MatDialogRef<EditProductDialogComponent>) {
  }

  @IntentMerge()
  ngOnInit(): void {
    if (!this.data?.productId) {
      throw new Error("Expected 'productId' not supplied");
    }
    this.productId = this.data.productId
  }

  @IntentIgnoreBody()
  save(): void {
  }

  @IntentIgnoreBody()
  viewDetails(): void {
    this.dialogRef.close();
    this.router.navigate(["/products", this.productId]);
  }
}