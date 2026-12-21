// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityService } from "./../../service-proxies/identity-service";
import { InfoResponseDto } from './../../service-proxies/models/api/services/identity/info-response-dto';
import { Component, OnInit } from "@angular/core";
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { finalize } from "rxjs";

@IntentMerge()
@Component({
  selector: 'app-profile-page',
  standalone: true,
  imports: [MatCardModule, MatProgressSpinnerModule],
  templateUrl: 'profile-page.component.html',
  styleUrls: ['profile-page.component.scss'],
})
export class ProfilePageComponent implements OnInit {
  serviceErrors = {
    loadProfileError: null as string | null,
  };
  isLoading = false;
  // @IntentIgnore()
  profile: InfoResponseDto | null = null;

  // @IntentMerge
  constructor(private readonly identityService: IdentityService) {
  }

  @IntentIgnoreBody()
  ngOnInit(): void {
    this.loadProfile();
  }

  @IntentIgnoreBody()
  loadProfile(): void {
    this.serviceErrors.loadProfileError = null;
    this.isLoading = true;
    this.identityService.getInfo()
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: profile => this.profile = profile,
        error: () => this.serviceErrors.loadProfileError = 'Your profile could not be loaded.'
      });
  }
}
