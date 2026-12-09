// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductsProxy } from "./../../service-proxies/proxies/products-proxy";
import { Component, OnInit } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { finalize } from "rxjs";

@IntentMerge()
@Component({
  selector: 'app-product-details-page',
  standalone: true,
  templateUrl: 'product-details-page.component.html',
  styleUrls: ['product-details-page.component.scss'],
})
export class ProductDetailsPageComponent implements OnInit {
  serviceErrors = {
    removeProductError: null as string | null,
  };
  isLoading = false;
  id: string = '';

  // @IntentMerge
  constructor(private route: ActivatedRoute, private router: Router, private readonly productsProxy: ProductsProxy) {
  }

  @IntentMerge()
  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      throw new Error("Expected 'id' not supplied");
    }
    this.id = id;
  }

  navigateToProductsPage(): void {
    this.router.navigate(['/products']);
  }

  @IntentIgnoreBody()
  removeProduct(): void {
  }
}