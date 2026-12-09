// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductDto } from "./../../service-proxies/models/dot-net-back-end-service/services/products/product-dto";
import { Component, OnInit } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-product-card',
  standalone: true,
  templateUrl: 'product-card.component.html',
  styleUrls: ['product-card.component.scss'],
})
export class ProductCardComponent implements OnInit {
  product: ProductDto = {
    id: '',
    name: '',
    description: '',
    sku: '',
    price: 0
  };

  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}