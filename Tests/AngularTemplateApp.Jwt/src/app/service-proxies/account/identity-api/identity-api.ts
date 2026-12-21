import { ForgotPasswordRequestDto } from "./../../../account/identity-api/forgot-password-request-dto";
import { AccessTokenResponseDto } from "./../../../account/identity-api/access-token-response-dto";
import { LoginRequestDto } from "./../../../account/identity-api/login-request-dto";
import { RefreshRequestDto } from "./../../../account/identity-api/refresh-request-dto";
import { RegisterRequestDto } from "./../../../account/identity-api/register-request-dto";
import { ResendConfirmationEmailRequestDto } from "./../../../account/identity-api/resend-confirmation-email-request-dto";
import { ResetPasswordRequestDto } from "./../../../account/identity-api/reset-password-request-dto";
import { Injectable } from "@angular/core";
import { environment } from "./../../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./../../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class IdentityApi {
  private readonly baseUrl = environment.identityApiConfig.services?.identityApi?.baseUrl ?? environment.identityApiConfig.baseUrl;
  private readonly timeoutMs = environment.identityApiConfig.services?.identityApi?.timeoutMs ?? environment.identityApiConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.identityApiConfig.services?.identityApi?.retries ?? environment.identityApiConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
  }

  public confirmEmail(userId: string, code: string, changedEmail: string | null): Observable<string> {
    const url = `${this.baseUrl}confirmEmail`;
    let httpParams = new HttpParams()
      .set("userId", userId)
      .set("code", code);
    
    if(changedEmail != null) {
      httpParams = httpParams.set("changedEmail", changedEmail);
    }
    return this.httpClient.get(url, { params: httpParams, responseType: 'text' })
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: string) => {
          return response.replace(/^["']|["']$/g, "");
        }),
        catchError(toApiRequestError)
      );
  }

  public forgotPassword(resetRequest: ForgotPasswordRequestDto): Observable<void> {
    const url = `${this.baseUrl}forgotPassword`;
    return this.httpClient.post<void>(url, resetRequest)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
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

  public refresh(refreshRequest: RefreshRequestDto): Observable<AccessTokenResponseDto> {
    const url = `${this.baseUrl}refresh`;
    return this.httpClient.post<AccessTokenResponseDto>(url, refreshRequest)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: AccessTokenResponseDto) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public register(register: RegisterRequestDto): Observable<void> {
    const url = `${this.baseUrl}register`;
    return this.httpClient.post<void>(url, register)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }

  public resendConfirmationEmail(resendRequest: ResendConfirmationEmailRequestDto): Observable<void> {
    const url = `${this.baseUrl}resendConfirmationEmail`;
    return this.httpClient.post<void>(url, resendRequest)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }

  public resetPassword(resetRequest: ResetPasswordRequestDto): Observable<void> {
    const url = `${this.baseUrl}resetPassword`;
    return this.httpClient.post<void>(url, resetRequest)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }
}