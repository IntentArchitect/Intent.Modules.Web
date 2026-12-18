// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-products-admin-page',
  standalone: true,
  templateUrl: 'products-admin-page.component.html',
  styleUrls: ['products-admin-page.component.scss'],
})
export class ProductsAdminPageComponent implements OnInit {
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}