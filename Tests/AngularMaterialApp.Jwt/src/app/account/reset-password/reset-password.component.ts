// @IntentMergeFile()
import { finalize } from 'rxjs';
import { inject, Component, OnInit } from '@angular/core';
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { IdentityApi } from './../../service-proxies/account/identity-api/identity-api';

@IntentMerge()
@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, MatCardModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'reset-password.component.html',
  styleUrls: ['reset-password.component.scss'],
})
export class ResetPasswordComponent implements OnInit {
  private readonly identityApi: IdentityApi = inject(IdentityApi);
  private readonly accountRouter: Router = inject(Router);
  private readonly accountRoute: ActivatedRoute = inject(ActivatedRoute);
  errorMessage: string | null = null;
  successMessage: string | null = null;
  form: FormGroup<{ email: FormControl<string>; resetCode: FormControl<string>; password: FormControl<string> }> = new FormGroup({
    email: new FormControl(this.accountRoute.snapshot.queryParamMap.get('email') ?? '', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    resetCode: new FormControl(this.accountRoute.snapshot.queryParamMap.get('code') ?? '', { nonNullable: true, validators: [Validators.required] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(6)] })
  });
  isSubmitting: boolean = false;

  // @IntentMerge
  constructor(private router: Router) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  navigateToLogin(): void {
    this.router.navigate(['/account', 'login']);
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
    this.identityApi.resetPassword({ email: value.email, resetCode: value.resetCode, newPassword: value.password })
      .pipe(finalize(() => this.isSubmitting = false))
      .subscribe({
        next: () => this.successMessage = 'Your password has been reset. You can now sign in.',
        error: () => this.errorMessage = 'The password could not be reset. The code may have expired.'
      });
  }
}