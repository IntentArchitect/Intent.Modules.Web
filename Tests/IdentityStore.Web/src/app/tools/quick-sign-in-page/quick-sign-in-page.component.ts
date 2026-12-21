// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityService } from "./../../service-proxies/identity-service";
import { Component, OnInit, inject } from "@angular/core";
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from "rxjs";
import { AuthService } from './../../auth/auth.service';

@IntentMerge()
@Component({
  selector: 'app-quick-sign-in-page',
  standalone: true,
  imports: [ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'quick-sign-in-page.component.html',
  styleUrls: ['quick-sign-in-page.component.scss'],
})
export class QuickSignInPageComponent implements OnInit {
  serviceErrors = {
    signInError: null as string | null,
  };
  isLoading = false;
  // @IntentIgnore()
  private readonly auth = inject(AuthService);
  // @IntentIgnore()
  private readonly router = inject(Router);
  // @IntentIgnore()
  form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required] })
  });

  // @IntentMerge
  constructor(private readonly identityService: IdentityService) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  @IntentIgnoreBody()
  signIn(email: string, password: string): void {
    this.serviceErrors.signInError = null;
    this.isLoading = true;
    this.identityService.login({ email, password, twoFactorCode: null, twoFactorRecoveryCode: null }, null, null)
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: tokens => {
          this.auth.startSession(tokens, email);
          this.router.navigateByUrl('/');
        },
        error: () => this.serviceErrors.signInError = 'Invalid email or password.'
      });
  }

  // @IntentIgnore()
  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { email, password } = this.form.getRawValue();
    this.signIn(email, password);
  }
}
