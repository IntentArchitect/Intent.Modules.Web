// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityApi } from "./../../service-proxies/account/identity-api/identity-api";
import { Component, OnInit } from "@angular/core";
import { ReactiveFormsModule, FormControl, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from "rxjs";

@IntentMerge()
@Component({
  selector: 'app-account-tools-page',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'account-tools-page.component.html',
  styleUrls: ['account-tools-page.component.scss'],
})
export class AccountToolsPageComponent implements OnInit {
  serviceErrors = {
    resendConfirmationError: null as string | null,
    sendResetCodeError: null as string | null
  };
  isLoading = false;
  // @IntentIgnore()
  email = new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] });
  // @IntentIgnore()
  message: string | null = null;

  // @IntentMerge
  constructor(private readonly identityApi: IdentityApi) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  @IntentIgnoreBody()
  resendConfirmation(email: string): void {
    this.message = null;
    this.serviceErrors.resendConfirmationError = null;
    this.isLoading = true;
    this.identityApi.resendConfirmationEmail({ email })
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.message = 'Confirmation email sent.',
        error: () => this.serviceErrors.resendConfirmationError = 'The confirmation email could not be sent.'
      });
  }

  @IntentIgnoreBody()
  sendResetCode(email: string): void {
    this.message = null;
    this.serviceErrors.sendResetCodeError = null;
    this.isLoading = true;
    this.identityApi.forgotPassword({ email })
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.message = 'Reset code sent.',
        error: () => this.serviceErrors.sendResetCodeError = 'The reset code could not be sent.'
      });
  }

  // @IntentIgnore()
  submit(action: 'resend' | 'reset'): void {
    if (this.email.invalid) {
      this.email.markAsTouched();
      return;
    }
    if (action === 'resend') {
      this.resendConfirmation(this.email.value);
    } else {
      this.sendResetCode(this.email.value);
    }
  }
}
