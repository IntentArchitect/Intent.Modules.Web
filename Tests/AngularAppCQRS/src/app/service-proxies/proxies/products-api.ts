import { ProductDto } from "./../models/dot-net-back-end-service/services/products/product-dto";
import { Injectable } from "@angular/core";
import { environment } from "./../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class ProductsApi {
  private readonly baseUrl = environment.dotNetBackEndServiceServiceConfig.services?.productsApi?.baseUrl ?? environment.dotNetBackEndServiceServiceConfig.baseUrl;
  private readonly timeoutMs = environment.dotNetBackEndServiceServiceConfig.services?.productsApi?.timeoutMs ?? environment.dotNetBackEndServiceServiceConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.dotNetBackEndServiceServiceConfig.services?.productsApi?.retries ?? environment.dotNetBackEndServiceServiceConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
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

  public getProducts(): Observable<ProductDto[]> {
    const url = `${this.baseUrl}api/products`;
    return this.httpClient.get<ProductDto[]>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: ProductDto[]) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }
}