// @IntentMergeFile()
import { inject, Component, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityApi } from './../../service-proxies/account/identity-api/identity-api';

@IntentMerge()
@Component({
  selector: 'app-confirm-email',
  standalone: true,
  imports: [RouterLink, MatCardModule, MatButtonModule],
  templateUrl: 'confirm-email.component.html',
  styleUrls: ['confirm-email.component.scss'],
})
export class ConfirmEmailComponent implements OnInit {
  private readonly identityApi: IdentityApi = inject(IdentityApi);
  private readonly accountRouter: Router = inject(Router);
  private readonly accountRoute: ActivatedRoute = inject(ActivatedRoute);
  errorMessage: string | null = null;
  successMessage: string | null = null;

  // @IntentMerge
  constructor(private router: Router) {
  }

  @IntentIgnoreBody()
  ngOnInit(): void {
    const userId = this.accountRoute.snapshot.queryParamMap.get('userId');
    const code = this.accountRoute.snapshot.queryParamMap.get('code');
    if (!userId || !code) {
      this.errorMessage = 'The confirmation link is incomplete.';
      return;
    }
    this.identityApi.confirmEmail(userId, code, this.accountRoute.snapshot.queryParamMap.get('changedEmail'))
      .subscribe({
        next: () => this.successMessage = 'Thank you for confirming your email.',
        error: () => this.errorMessage = 'Your email could not be confirmed. The link may have expired.'
      });
  }

  navigateToLogin(): void {
    this.router.navigate(['/account', 'login']);
  }
}