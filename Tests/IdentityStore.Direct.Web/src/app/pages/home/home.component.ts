// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { NotesService } from "./../../service-proxies/notes/notes-service";
import { Component, OnInit, inject } from "@angular/core";
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { finalize } from "rxjs";
import { AuthService } from './../../auth/auth.service';
import { HasRoleDirective } from './../../auth/has-role.directive';

@IntentMerge()
@Component({
  selector: 'app-home',
  standalone: true,
  imports: [DatePipe, RouterLink, HasRoleDirective],
  templateUrl: 'home.component.html',
  styleUrls: ['home.component.scss'],
})
export class HomeComponent implements OnInit {
  serviceErrors = {
    loadServerTimeError: null as string | null,
  };
  isLoading = false;
  // @IntentIgnore()
  readonly auth = inject(AuthService);
  // @IntentIgnore()
  serverTime: Date | null = null;

  // @IntentMerge
  constructor(private readonly notesService: NotesService) {
  }

  @IntentIgnoreBody()
  ngOnInit(): void {
    this.loadServerTime();
  }

  @IntentIgnoreBody()
  loadServerTime(): void {
    this.isLoading = true;
    this.serviceErrors.loadServerTimeError = null;
    this.notesService.getServerTime()
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: time => this.serverTime = time,
        error: () => this.serviceErrors.loadServerTimeError = 'The server time could not be loaded.'
      });
  }
}
