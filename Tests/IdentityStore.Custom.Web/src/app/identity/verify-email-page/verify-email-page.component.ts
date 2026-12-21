// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityApi } from "./../../service-proxies/account/identity-api/identity-api";
import { Component, OnInit, inject } from "@angular/core";
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from "rxjs";

@IntentMerge()
@Component({
  selector: 'app-verify-email-page',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'verify-email-page.component.html',
  styleUrls: ['verify-email-page.component.scss'],
})
export class VerifyEmailPageComponent implements OnInit {
  serviceErrors = {
    confirmError: null as string | null,
    resendError: null as string | null
  };
  isLoading = false;
  // @IntentIgnore()
  private readonly route = inject(ActivatedRoute);
  // @IntentIgnore()
  successMessage: string | null = null;
  // @IntentIgnore()
  confirming = false;
  // @IntentIgnore()
  form = new FormGroup({ email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }) });

  // @IntentMerge
  constructor(private router: Router, private readonly identityApi: IdentityApi) {
  }

  @IntentIgnoreBody()
  ngOnInit(): void {
    const query = this.route.snapshot.queryParamMap;
    if (!query.has('userId') && !query.has('code')) {
      return;
    }
    this.confirming = true;
    const userId = query.get('userId');
    const code = query.get('code');
    if (!userId || !code) {
      this.serviceErrors.confirmError = 'The confirmation link is incomplete.';
      return;
    }
    this.confirm(userId, code);
  }

  @IntentIgnoreBody()
  confirm(userId: string, code: string): void {
    this.isLoading = true;
    this.identityApi.confirmEmail(userId, code, null)
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.successMessage = 'Thank you for confirming your email.',
        error: () => this.serviceErrors.confirmError = 'Your email could not be confirmed. The link may have expired.'
      });
  }

  navigateToSignInPage(): void {
    this.router.navigate(['/sign-in']);
  }

  @IntentIgnoreBody()
  resend(email: string): void {
    this.serviceErrors.resendError = null;
    this.successMessage = null;
    this.isLoading = true;
    this.identityApi.resendConfirmationEmail({ email })
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.successMessage = 'If that email has an account, the confirmation link is on its way.',
        error: () => this.serviceErrors.resendError = 'The confirmation email could not be sent. Try again.'
      });
  }

  // @IntentIgnore()
  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.resend(this.form.controls.email.value);
  }
}