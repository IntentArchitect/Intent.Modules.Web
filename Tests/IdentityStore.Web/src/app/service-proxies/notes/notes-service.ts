import { CreateNoteCommand } from "./../models/api/services/notes/create-note-command";
import { NoteDto } from "./../models/api/services/notes/note-dto";
import { Injectable } from "@angular/core";
import { environment } from "./../../../environments/environment";
import { timeout, retry, map, catchError } from "rxjs/operators";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { toApiRequestError } from "./../models/api-request-error";


@Injectable({
  providedIn: 'root'
})
export class NotesService {
  private readonly baseUrl = environment.identityStoreApiServiceConfig.services?.notesService?.baseUrl ?? environment.identityStoreApiServiceConfig.baseUrl;
  private readonly timeoutMs = environment.identityStoreApiServiceConfig.services?.notesService?.timeoutMs ?? environment.identityStoreApiServiceConfig.timeoutMs ?? 10_000;
  private readonly retries = environment.identityStoreApiServiceConfig.services?.notesService?.retries ?? environment.identityStoreApiServiceConfig.retries ?? 0;

  constructor(private httpClient: HttpClient) {
  }

  public createNote(command: CreateNoteCommand): Observable<string> {
    const url = `${this.baseUrl}api/notes`;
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

  public deleteNote(id: string): Observable<void> {
    const url = `${this.baseUrl}api/notes/${encodeURIComponent(id)}`;
    return this.httpClient.delete<void>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        catchError(toApiRequestError)
      );
  }

  public getAllNotes(): Observable<NoteDto[]> {
    const url = `${this.baseUrl}api/admin/notes`;
    return this.httpClient.get<NoteDto[]>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: NoteDto[]) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public getMyNotes(): Observable<NoteDto[]> {
    const url = `${this.baseUrl}api/notes`;
    return this.httpClient.get<NoteDto[]>(url)
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: NoteDto[]) => {
          return response;
        }),
        catchError(toApiRequestError)
      );
  }

  public getServerTime(): Observable<Date> {
    const url = `${this.baseUrl}api/public/time`;
    return this.httpClient.get(url, { responseType: 'text' })
      .pipe(
        timeout(this.timeoutMs),
        retry(this.retries),
        map((response: string) => {
          return new Date(response.replace(/^["']|["']$/g, ""));
        }),
        catchError(toApiRequestError)
      );
  }
}