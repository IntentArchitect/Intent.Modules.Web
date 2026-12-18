import { ProductDto } from "./../models/dot-net-back-end-service/services/products/product-dto";
import { UpdateProductCommand } from "./../models/dot-net-back-end-service/services/products/update-product-command";
import { Injectable } from "@angular/core";
import { environment } from "./../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class ProductsService {
  private readonly baseUrl = environment.dotNetBackEndServiceServiceConfig.services?.productsService?.baseUrl ?? environment.dotNetBackEndServiceServiceConfig.baseUrl;
  private readonly timeoutMs = environment.dotNetBackEndServiceServiceConfig.services?.productsService?.timeoutMs ?? environment.dotNetBackEndServiceServiceConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.dotNetBackEndServiceServiceConfig.services?.productsService?.retries ?? environment.dotNetBackEndServiceServiceConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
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