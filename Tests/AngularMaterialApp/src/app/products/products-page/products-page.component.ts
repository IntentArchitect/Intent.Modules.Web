// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { ProductsService } from "./../../service-proxies/products/products-service";
import { WeatherForecast } from "./../../contracts/weather-forecast";
import { ProductsProxy } from "./../../service-proxies/proxies/products-proxy";
import { NotesApi } from "./../../service-proxies/proxies/notes-api";
import { Component, OnInit } from "@angular/core";
import { Router } from "@angular/router";
import { finalize } from "rxjs";
import { MatDialog } from "@angular/material/dialog";
import { EditProductDialogComponent } from "../edit-product-dialog/edit-product-dialog.component";

interface ProductFilter {
  search: string | null;
}

@IntentMerge()
@Component({
  selector: 'app-products-page',
  standalone: true,
  templateUrl: 'products-page.component.html',
  styleUrls: ['products-page.component.scss'],
})
export class ProductsPageComponent implements OnInit {
  serviceErrors = {
    loadProductsError: null as string | null,
    loadProductsViaProxyError: null as string | null,
    loadWeatherError: null as string | null,
    addNoteError: null as string | null
  };
  isLoading = false;
  productsShown = 0;

  // @IntentMerge
  constructor(private router: Router,
      private readonly productsService: ProductsService,
      private readonly productsProxy: ProductsProxy,
      private readonly notesApi: NotesApi,
      private dialog: MatDialog) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  @IntentIgnoreBody()
  addNote(text: string): void {
  }

  @IntentIgnoreBody()
  editInDialog(productId: string): void {
    this.dialog.open(EditProductDialogComponent, { data: { productId } });
  }

  @IntentIgnoreBody()
  editProduct(productId: string): void {
  }

  @IntentIgnoreBody()
  loadProducts(): void {
  }

  @IntentIgnoreBody()
  loadProductsViaProxy(): void {
    this.productsProxy.listProducts().subscribe(products => this.productsShown = products.length);
  }

  @IntentIgnoreBody()
  loadWeather(city: string): WeatherForecast[] {
    this.notesApi.getForecast(city, 5).subscribe();
    return [];
  }

  navigateToProductDetailsPage(id: string): void {
    this.router.navigate(['/products', id]);
  }

  @IntentIgnoreBody()
  openProduct(id: string): void {
    this.router.navigate(["/products", id]);
  }

  @IntentIgnoreBody()
  productCount(): number {
    return this.productsShown;
  }
}