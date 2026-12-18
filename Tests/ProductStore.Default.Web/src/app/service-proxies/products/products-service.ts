import { CreateProductCommand } from "./../models/api/services/products/create-product-command";
import { ProductDto } from "./../models/api/services/products/product-dto";
import { GetProductsQuery } from "./../models/api/services/products/get-products-query";
import { UpdateProductCommand } from "./../models/api/services/products/update-product-command";
import { Injectable } from "@angular/core";
import { environment } from "./../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { PagedResult } from "./../models/paged-result";
import { toApiRequestError } from "./../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class ProductsService {
  private readonly baseUrl = environment.productStoreApiServiceConfig.services?.productsService?.baseUrl ?? environment.productStoreApiServiceConfig.baseUrl;
  private readonly timeoutMs = environment.productStoreApiServiceConfig.services?.productsService?.timeoutMs ?? environment.productStoreApiServiceConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.productStoreApiServiceConfig.services?.productsService?.retries ?? environment.productStoreApiServiceConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
  }

  public createProduct(command: CreateProductCommand): Observable<string> {
    const url = `${this.baseUrl}api/products`;
    return this.httpClient.post(url, command, { responseType: 'text' })
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: string) => {
          return response.replace(/^["']|["']$/g, "");
        }),
        catchError(toApiRequestError)
      );
  }

  public deleteProduct(id: string): Observable<void> {
    const url = `${this.baseUrl}api/products/${encodeURIComponent(id)}`;
    return this.httpClient.delete<void>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }

  public getProductById(id: string): Observable<ProductDto> {
    const url = `${this.baseUrl}api/products/${encodeURIComponent(id)}`;
    return this.httpClient.get<ProductDto>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: ProductDto) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public getProducts(query: GetProductsQuery): Observable<PagedResult<ProductDto>> {
    const url = `${this.baseUrl}api/products`;
    let httpParams = new HttpParams()
      .set("pageNo", query.pageNo)
      .set("pageSize", query.pageSize);

    if (query.searchText != null) {
      httpParams = httpParams.set("searchText", query.searchText);
    }
    return this.httpClient.get<PagedResult<ProductDto>>(url, { params: httpParams })
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: PagedResult<ProductDto>) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public updateProduct(command: UpdateProductCommand): Observable<void> {
    const url = `${this.baseUrl}api/products/${encodeURIComponent(command.id)}`;
    return this.httpClient.put<void>(url, command)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }
}