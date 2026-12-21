import { InfoResponseDto } from "./models/api/services/identity/info-response-dto";
import { AccessTokenResponseDto } from "./models/api/services/identity/access-token-response-dto";
import { LoginRequestDto } from "./models/api/services/identity/login-request-dto";
import { Injectable } from "@angular/core";
import { environment } from "./../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class IdentityService {
  private readonly baseUrl = environment.identityStoreApiServiceConfig.services?.identityService?.baseUrl ?? environment.identityStoreApiServiceConfig.baseUrl;
  private readonly timeoutMs = environment.identityStoreApiServiceConfig.services?.identityService?.timeoutMs ?? environment.identityStoreApiServiceConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.identityStoreApiServiceConfig.services?.identityService?.retries ?? environment.identityStoreApiServiceConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
  }

  public getInfo(): Observable<InfoResponseDto> {
    const url = `${this.baseUrl}manage/info`;
    return this.httpClient.get<InfoResponseDto>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: InfoResponseDto) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public login(login: LoginRequestDto, useCookies: boolean | null, useSessionCookies: boolean | null): Observable<AccessTokenResponseDto> {
    const url = `${this.baseUrl}login`;
    let httpParams = new HttpParams();
    
    if(useCookies != null) {
      httpParams = httpParams.set("useCookies", useCookies);
    }
    
    if(useSessionCookies != null) {
      httpParams = httpParams.set("useSessionCookies", useSessionCookies);
    }
    return this.httpClient.post<AccessTokenResponseDto>(url, login, { params: httpParams })
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: AccessTokenResponseDto) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }
}