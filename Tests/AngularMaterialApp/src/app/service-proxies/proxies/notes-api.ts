import { Note } from "./../../contracts/note";
import { NoteRequest } from "./../../contracts/note-request";
import { WeatherForecast } from "./../../contracts/weather-forecast";
import { Injectable } from "@angular/core";
import { environment } from "./../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class NotesApi {
  private readonly baseUrl = environment.notesApiConfig.services?.notesApi?.baseUrl ?? environment.notesApiConfig.baseUrl;
  private readonly timeoutMs = environment.notesApiConfig.services?.notesApi?.timeoutMs ?? environment.notesApiConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.notesApiConfig.services?.notesApi?.retries ?? environment.notesApiConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
  }

  public createNote(request: NoteRequest): Observable<Note> {
    const url = `${this.baseUrl}notes`;
    return this.httpClient.post<Note>(url, request)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: Note) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public deleteNote(id: string): Observable<void> {
    const url = `${this.baseUrl}notes/${encodeURIComponent(id)}`;
    return this.httpClient.delete<void>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }

  public getForecast(city: string, days: number): Observable<WeatherForecast[]> {
    const url = `${this.baseUrl}forecast/${encodeURIComponent(city)}`;
    let httpParams = new HttpParams()
      .set("days", days);
    return this.httpClient.get<WeatherForecast[]>(url, { params: httpParams })
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: WeatherForecast[]) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public patchNote(id: string, request: NoteRequest): Observable<Note> {
    const url = `${this.baseUrl}notes/${encodeURIComponent(id)}`;
    return this.httpClient.patch<Note>(url, request)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: Note) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public replaceNote(id: string, request: NoteRequest): Observable<void> {
    const url = `${this.baseUrl}notes/${encodeURIComponent(id)}`;
    return this.httpClient.put<void>(url, request)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }
}