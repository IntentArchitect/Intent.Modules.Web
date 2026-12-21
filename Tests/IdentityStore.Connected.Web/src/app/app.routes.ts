import { Routes } from '@angular/router';
import { ConfirmEmailComponent } from './account/confirm-email/confirm-email.component';
import { ForbiddenComponent } from './account/forbidden/forbidden.component';
import { ForgotPasswordComponent } from './account/forgot-password/forgot-password.component';
import { RegisterComponent } from './account/register/register.component';
import { ResendEmailConfirmationComponent } from './account/resend-email-confirmation/resend-email-confirmation.component';
import { ResetPasswordComponent } from './account/reset-password/reset-password.component';
import { SignInComponent } from './account/sign-in/sign-in.component';
import { authGuard } from './auth/auth.guard';
import { AdminNotesPageComponent } from './notes/admin-notes-page/admin-notes-page.component';
import { NotesPageComponent } from './notes/notes-page/notes-page.component';
import { ExamplePageComponent } from './pages/example-page/example-page.component';
import { HomeComponent } from './pages/home/home.component';

export const routes: Routes = [
  { path: 'account/confirm-email', component: ConfirmEmailComponent },
  { path: 'auth/forbidden', component: ForbiddenComponent },
  { path: 'account/forgot-password', component: ForgotPasswordComponent },
  { path: 'account/register', component: RegisterComponent },
  { path: 'account/resend-email-confirmation', component: ResendEmailConfirmationComponent },
  { path: 'account/reset-password', component: ResetPasswordComponent },
  { path: 'auth/sign-in', component: SignInComponent },
  { path: 'admin/notes', component: AdminNotesPageComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'notes', component: NotesPageComponent, canActivate: [authGuard] },
  { path: 'example-page/:title', component: ExamplePageComponent },
  { path: '', component: HomeComponent },
];