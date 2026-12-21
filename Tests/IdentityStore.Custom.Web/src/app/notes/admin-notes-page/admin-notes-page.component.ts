// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { NoteDto } from "./../../service-proxies/models/api/services/notes/note-dto";
import { NotesService } from "./../../service-proxies/notes/notes-service";
import { Component, OnInit } from "@angular/core";
import { DatePipe } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { finalize } from "rxjs";
import { ApiRequestError } from './../../service-proxies/models/api-request-error';

@IntentMerge()
@Component({
  selector: 'app-admin-notes-page',
  standalone: true,
  imports: [DatePipe, MatProgressSpinnerModule, MatTableModule],
  templateUrl: 'admin-notes-page.component.html',
  styleUrls: ['admin-notes-page.component.scss'],
})
export class AdminNotesPageComponent implements OnInit {
  serviceErrors = {
    loadNotesError: null as string | null,
  };
  isLoading = false;
  // @IntentIgnore()
  notes: NoteDto[] = [];
  // @IntentIgnore()
  readonly displayedColumns = ['ownerEmail', 'title', 'createdAt'];

  // @IntentMerge
  constructor(private readonly notesService: NotesService) {
  }

  @IntentIgnoreBody()
  ngOnInit(): void {
    this.loadNotes();
  }

  @IntentIgnoreBody()
  loadNotes(): void {
    this.isLoading = true;
    this.serviceErrors.loadNotesError = null;
    this.notesService.getAllNotes()
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: notes => this.notes = notes,
        error: (error: unknown) => this.serviceErrors.loadNotesError = error instanceof ApiRequestError
          ? `The notes could not be loaded (${error.status}: ${error.message})`
          : 'The notes could not be loaded.'
      });
  }
}
