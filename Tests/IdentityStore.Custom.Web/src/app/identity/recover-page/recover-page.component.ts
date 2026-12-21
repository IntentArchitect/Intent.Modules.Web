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
  selector: 'app-recover-page',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'recover-page.component.html',
  styleUrls: ['recover-page.component.scss'],
})
export class RecoverPageComponent implements OnInit {
  serviceErrors = {
    sendCodeError: null as string | null,
    resetPasswordError: null as string | null
  };
  isLoading = false;
  // @IntentIgnore()
  private readonly route = inject(ActivatedRoute);
  // @IntentIgnore()
  successMessage: string | null = null;
  // @IntentIgnore()
  hasCode = false;
  // @IntentIgnore()
  form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    resetCode: new FormControl('', { nonNullable: true }),
    password: new FormControl('', { nonNullable: true })
  });

  // @IntentMerge
  constructor(private router: Router, private readonly identityApi: IdentityApi) {
  }

  @IntentIgnoreBody()
  ngOnInit(): void {
    const query = this.route.snapshot.queryParamMap;
    this.hasCode = query.has('code');
    this.form.patchValue({ email: query.get('email') ?? '', resetCode: query.get('code') ?? '' });
    if (this.hasCode) {
      this.form.controls.resetCode.addValidators(Validators.required);
      this.form.controls.password.addValidators([Validators.required, Validators.minLength(6)]);
    }
  }

  navigateToSignInPage(): void {
    this.router.navigate(['/sign-in']);
  }

  @IntentIgnoreBody()
  resetPassword(email: string, code: string, newPassword: string): void {
    this.serviceErrors.resetPasswordError = null;
    this.successMessage = null;
    this.isLoading = true;
    this.identityApi.resetPassword({ email, resetCode: code, newPassword })
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.successMessage = 'Your password has been reset. You can now sign in.',
        error: () => this.serviceErrors.resetPasswordError = 'The password could not be reset. The code may have expired.'
      });
  }

  @IntentIgnoreBody()
  sendCode(email: string): void {
    this.serviceErrors.sendCodeError = null;
    this.successMessage = null;
    this.isLoading = true;
    this.identityApi.forgotPassword({ email })
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.successMessage = 'If that email has an account, a reset code is on its way.',
        error: () => this.serviceErrors.sendCodeError = 'The reset code could not be sent. Try again.'
      });
  }

  // @IntentIgnore()
  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { email, resetCode, password } = this.form.getRawValue();
    if (this.hasCode) {
      this.resetPassword(email, resetCode, password);
    } else {
      this.sendCode(email);
    }
  }
}