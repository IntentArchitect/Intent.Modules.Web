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
  selector: 'app-forgot-password',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, MatCardModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'forgot-password.component.html',
  styleUrls: ['forgot-password.component.scss'],
})
export class ForgotPasswordComponent implements OnInit {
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
    this.identityApi.forgotPassword({ email: value.email })
      .pipe(finalize(() => this.isSubmitting = false))
      .subscribe({
        next: () => this.successMessage = 'If that email has an account, a reset code is on its way.',
        error: () => this.errorMessage = 'The reset code could not be sent. Try again.'
      });
  }
}