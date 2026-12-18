// @IntentMergeFile()
import { inject, Component, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { AuthService } from './../../auth/auth.service';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';

@IntentMerge()
@Component({
  selector: 'app-confirm-email',
  standalone: true,
  imports: [RouterLink, MatCardModule, MatButtonModule],
  templateUrl: 'confirm-email.component.html',
  styleUrls: ['confirm-email.component.scss'],
})
export class ConfirmEmailComponent implements OnInit {
  private readonly auth: AuthService = inject(AuthService);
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
    this.auth.confirmEmail(userId, code, this.accountRoute.snapshot.queryParamMap.get('changedEmail'))
      .subscribe({
        next: () => this.successMessage = 'Thank you for confirming your email.',
        error: () => this.errorMessage = 'Your email could not be confirmed. The link may have expired.'
      });
  }

  navigateToLogin(): void {
    this.router.navigate(['/account', 'login']);
  }
}