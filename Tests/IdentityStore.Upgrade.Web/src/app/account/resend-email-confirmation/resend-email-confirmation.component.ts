// @IntentMergeFile()
import { finalize } from 'rxjs';
import { inject, Component, OnInit } from '@angular/core';
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { RouterLink } from '@angular/router';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityApi } from './../../service-proxies/account/identity-api/identity-api';

@IntentMerge()
@Component({
  selector: 'app-resend-email-confirmation',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, MatCardModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'resend-email-confirmation.component.html',
  styleUrls: ['resend-email-confirmation.component.scss'],
})
export class ResendEmailConfirmationComponent implements OnInit {
  private readonly identityApi: IdentityApi = inject(IdentityApi);
  errorMessage: string | null = null;
  successMessage: string | null = null;
  form: FormGroup<{ email: FormControl<string> }> = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] })
  });
  isSubmitting: boolean = false;

  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  @IntentIgnoreBody()
  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isSubmitting = true;
    this.errorMessage = null;
    this.successMessage = null;
    const value = this.form.getRawValue();
    this.identityApi.resendConfirmationEmail({ email: value.email })
      .pipe(finalize(() => this.isSubmitting = false))
      .subscribe({
        next: () => this.successMessage = 'If that email has an account, the confirmation link is on its way.',
        error: () => this.errorMessage = 'The confirmation email could not be sent. Try again.'
      });
  }
}