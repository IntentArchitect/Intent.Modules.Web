// @IntentMergeFile()
import { Inject, Component, OnInit } from '@angular/core';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';

@IntentMerge()
@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  templateUrl: 'confirm-dialog.component.html',
  styleUrls: ['confirm-dialog.component.scss'],
})
export class ConfirmDialogComponent implements OnInit {
  message: string = '';

  // @IntentMerge
  constructor(@Inject(MAT_DIALOG_DATA) public data: { message: string }, private dialogRef: MatDialogRef<ConfirmDialogComponent>) {
  }

  @IntentMerge()
  ngOnInit(): void {
    if (!this.data?.message) {
      throw new Error("Expected 'message' not supplied");
    }
    this.message = this.data.message
  }
}