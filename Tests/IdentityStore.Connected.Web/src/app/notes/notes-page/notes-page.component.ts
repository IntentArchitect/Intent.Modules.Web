// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { NoteDto } from "./../../service-proxies/models/api/services/notes/note-dto";
import { NotesService } from "./../../service-proxies/notes/notes-service";
import { Component, OnInit } from "@angular/core";
import { DatePipe } from '@angular/common';
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { finalize } from "rxjs";
import { ApiRequestError } from './../../service-proxies/models/api-request-error';

@IntentMerge()
@Component({
  selector: 'app-notes-page',
  standalone: true,
  imports: [DatePipe, ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatIconModule, MatInputModule, MatListModule, MatProgressSpinnerModule],
  templateUrl: 'notes-page.component.html',
  styleUrls: ['notes-page.component.scss'],
})
export class NotesPageComponent implements OnInit {
  serviceErrors = {
    loadNotesError: null as string | null,
    addNoteError: null as string | null,
    deleteNoteError: null as string | null
  };
  isLoading = false;
  // @IntentIgnore()
  notes: NoteDto[] = [];
  // @IntentIgnore()
  form = new FormGroup({
    title: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    content: new FormControl('', { nonNullable: true })
  });

  // @IntentMerge
  constructor(private readonly notesService: NotesService) {
  }

  @IntentIgnoreBody()
  ngOnInit(): void {
    this.loadNotes();
  }

  @IntentIgnoreBody()
  addNote(title: string, content: string): void {
    this.serviceErrors.addNoteError = null;
    this.notesService.createNote({ title, content })
      .subscribe({
        next: () => {
          this.form.reset();
          this.loadNotes();
        },
        error: (error: unknown) => this.serviceErrors.addNoteError = describe(error, 'The note could not be added.')
      });
  }

  @IntentIgnoreBody()
  deleteNote(id: string): void {
    this.serviceErrors.deleteNoteError = null;
    this.notesService.deleteNote(id)
      .subscribe({
        next: () => this.loadNotes(),
        error: (error: unknown) => this.serviceErrors.deleteNoteError = describe(error, 'The note could not be deleted.')
      });
  }

  @IntentIgnoreBody()
  loadNotes(): void {
    this.isLoading = true;
    this.serviceErrors.loadNotesError = null;
    this.notesService.getMyNotes()
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: notes => this.notes = notes,
        error: (error: unknown) => this.serviceErrors.loadNotesError = describe(error, 'Your notes could not be loaded.')
      });
  }

  // @IntentIgnore()
  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { title, content } = this.form.getRawValue();
    this.addNote(title, content);
  }
}

// @IntentIgnore()
function describe(error: unknown, fallback: string): string {
  return error instanceof ApiRequestError ? `${fallback} (${error.status}: ${error.message})` : fallback;
}
