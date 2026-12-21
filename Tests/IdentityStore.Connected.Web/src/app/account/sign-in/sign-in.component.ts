// @IntentMergeFile()
import { finalize } from 'rxjs';
import { inject, Component, OnInit } from '@angular/core';
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { AuthService } from './../../auth/auth.service';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { AuthApi } from './../../service-proxies/account/identity-api/auth-api';

@IntentMerge()
@Component({
  selector: 'app-sign-in',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, MatCardModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'sign-in.component.html',
  styleUrls: ['sign-in.component.scss'],
})
export class SignInComponent implements OnInit {
  private readonly identityApi: AuthApi = inject(AuthApi);
  private readonly auth: AuthService = inject(AuthService);
  private readonly accountRouter: Router = inject(Router);
  private readonly accountRoute: ActivatedRoute = inject(ActivatedRoute);
  errorMessage: string | null = null;
  form: FormGroup<{ email: FormControl<string>; password: FormControl<string> }> = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required] })
  });
  isSubmitting: boolean = false;

  // @IntentMerge
  constructor(private router: Router) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  navigateToForgotPassword(): void {
    this.router.navigate(['/account', 'forgot-password']);
  }

  navigateToRegister(): void {
    this.router.navigate(['/account', 'register']);
  }

  navigateToResendEmailConfirmation(): void {
    this.router.navigate(['/account', 'resend-email-confirmation']);
  }

  @IntentIgnoreBody()
  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isSubmitting = true;
    this.errorMessage = null;
    const { email, password } = this.form.getRawValue();
    this.identityApi.login({ email, password, twoFactorCode: null, twoFactorRecoveryCode: null }, null, null)
      .pipe(finalize(() => this.isSubmitting = false))
      .subscribe({
        next: response => {
          this.auth.startSession(response, email);
          this.accountRouter.navigateByUrl(this.accountRoute.snapshot.queryParamMap.get('returnUrl') || '/');
        },
        error: () => this.errorMessage = 'Invalid email or password.'
      });
  }
}