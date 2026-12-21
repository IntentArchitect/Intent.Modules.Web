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
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, MatCardModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: 'register.component.html',
  styleUrls: ['register.component.scss'],
})
export class RegisterComponent implements OnInit {
  private readonly identityApi: IdentityApi = inject(IdentityApi);
  errorMessage: string | null = null;
  successMessage: string | null = null;
  form: FormGroup<{ email: FormControl<string>; password: FormControl<string> }> = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(6)] })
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
    this.identityApi.register({ email: value.email, password: value.password })
      .pipe(finalize(() => this.isSubmitting = false))
      .subscribe({
        next: () => this.successMessage = 'Your account has been created. Check your email to confirm it, then sign in.',
        error: () => this.errorMessage = 'Registration failed. The email may already be in use, or the password may not meet the requirements.'
      });
  }
}