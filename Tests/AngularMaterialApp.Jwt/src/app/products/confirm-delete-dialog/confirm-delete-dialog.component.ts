// @IntentMergeFile()
import { Inject, Component, OnInit } from '@angular/core';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';

@IntentMerge()
@Component({
  selector: 'app-confirm-delete-dialog',
  standalone: true,
  templateUrl: 'confirm-delete-dialog.component.html',
  styleUrls: ['confirm-delete-dialog.component.scss'],
})
export class ConfirmDeleteDialogComponent implements OnInit {
  productId: string = '';

  // @IntentMerge
  constructor(@Inject(MAT_DIALOG_DATA) public data: { productId: string }, private dialogRef: MatDialogRef<ConfirmDeleteDialogComponent>) {
  }

  @IntentMerge()
  ngOnInit(): void {
    if (!this.data?.productId) {
      throw new Error("Expected 'productId' not supplied");
    }
    this.productId = this.data.productId
  }
}