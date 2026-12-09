// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, EventEmitter, Input, OnInit, Output } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-confirm-delete-product-dialog',
  standalone: true,
  templateUrl: 'confirm-delete-product-dialog.component.html',
  styleUrls: ['confirm-delete-product-dialog.component.scss'],
})
export class ConfirmDeleteProductDialogComponent implements OnInit {
  @Input() productName: string = '';
  @Output() confirmed = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();

  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  onConfirm(): void {
    this.confirmed.emit();
  }

  onCancel(): void {
    this.cancelled.emit();
  }
}