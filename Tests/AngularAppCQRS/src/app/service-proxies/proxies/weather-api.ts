import { Forecast } from "./../../weather/forecast";
import { Observation } from "./../../weather/observation";
import { Injectable } from "@angular/core";
import { environment } from "./../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class WeatherApi {
  private readonly baseUrl = environment.weatherApiConfig.services?.weatherApi?.baseUrl ?? environment.weatherApiConfig.baseUrl;
  private readonly timeoutMs = environment.weatherApiConfig.services?.weatherApi?.timeoutMs ?? environment.weatherApiConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.weatherApiConfig.services?.weatherApi?.retries ?? environment.weatherApiConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
  }

  public getForecast(city: string, days: number): Observable<Forecast> {
    const url = `${this.baseUrl}forecast/${encodeURIComponent(city)}`;
    let httpParams = new HttpParams()
      .set("days", days);
    return this.httpClient.get<Forecast>(url, { params: httpParams })
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: Forecast) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public submitObservation(observation: Observation): Observable<void> {
    const url = `${this.baseUrl}observations`;
    return this.httpClient.post<void>(url, observation)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }
}