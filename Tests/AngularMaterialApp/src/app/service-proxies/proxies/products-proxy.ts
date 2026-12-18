import { CreateProductCommand } from "./../models/dot-net-back-end-service/services/products/create-product-command";
import { ProductDto } from "./../models/dot-net-back-end-service/services/products/product-dto";
import { JsonResponse } from "./../models/json-response";
import { Injectable } from "@angular/core";
import { environment } from "./../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class ProductsProxy {
  private readonly baseUrl = environment.dotNetBackEndServiceServiceConfig.services?.productsProxy?.baseUrl ?? environment.dotNetBackEndServiceServiceConfig.baseUrl;
  private readonly timeoutMs = environment.dotNetBackEndServiceServiceConfig.services?.productsProxy?.timeoutMs ?? environment.dotNetBackEndServiceServiceConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.dotNetBackEndServiceServiceConfig.services?.productsProxy?.retries ?? environment.dotNetBackEndServiceServiceConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
  }

  public addProduct(command: CreateProductCommand): Observable<string> {
    const url = `${this.baseUrl}api/products`;
    return this.httpClient.post<JsonResponse<string>>(url, command)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: JsonResponse<string>) => {
          return response.value;
        }),
        catchError(toApiRequestError)
      );
  }

  public findProduct(id: string): Observable<ProductDto> {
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

  public getProduct(id: string): Observable<ProductDto> {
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

  public listProducts(): Observable<ProductDto[]> {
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

  public removeProduct(id: string): Observable<void> {
    const url = `${this.baseUrl}api/products/${encodeURIComponent(id)}`;
    return this.httpClient.delete<void>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }
}