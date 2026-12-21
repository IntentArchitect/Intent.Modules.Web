// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityApi } from "./../../service-proxies/account/identity-api/identity-api";
import { Component, OnInit } from "@angular/core";
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from "rxjs";

@IntentMerge()
@Component({
  selector: 'app-sign-up-page',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'sign-up-page.component.html',
  styleUrls: ['sign-up-page.component.scss'],
})
export class SignUpPageComponent implements OnInit {
  serviceErrors = {
    signUpError: null as string | null,
  };
  isLoading = false;
  // @IntentIgnore()
  successMessage: string | null = null;
  // @IntentIgnore()
  form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(6)] })
  });

  // @IntentMerge
  constructor(private router: Router, private readonly identityApi: IdentityApi) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  navigateToSignInPage(): void {
    this.router.navigate(['/sign-in']);
  }

  @IntentIgnoreBody()
  signUp(email: string, password: string): void {
    this.serviceErrors.signUpError = null;
    this.successMessage = null;
    this.isLoading = true;
    this.identityApi.register({ email, password })
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.successMessage = 'Your account has been created. Check your email to confirm it, then sign in.',
        error: () => this.serviceErrors.signUpError = 'Registration failed. The email may already be in use, or the password may not meet the requirements.'
      });
  }

  // @IntentIgnore()
  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { email, password } = this.form.getRawValue();
    this.signUp(email, password);
  }
}