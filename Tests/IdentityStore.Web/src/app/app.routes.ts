import { Routes } from '@angular/router';
import { AccessDeniedComponent } from './account/access-denied/access-denied.component';
import { ConfirmEmailComponent } from './account/confirm-email/confirm-email.component';
import { ForgotPasswordComponent } from './account/forgot-password/forgot-password.component';
import { LoginComponent } from './account/login/login.component';
import { RegisterComponent } from './account/register/register.component';
import { ResendEmailConfirmationComponent } from './account/resend-email-confirmation/resend-email-confirmation.component';
import { ResetPasswordComponent } from './account/reset-password/reset-password.component';
import { authGuard } from './auth/auth.guard';
import { AdminNotesPageComponent } from './notes/admin-notes-page/admin-notes-page.component';
import { NotesPageComponent } from './notes/notes-page/notes-page.component';
import { ExamplePageComponent } from './pages/example-page/example-page.component';
import { HomeComponent } from './pages/home/home.component';
import { AccountToolsPageComponent } from './tools/account-tools-page/account-tools-page.component';
import { ProfilePageComponent } from './tools/profile-page/profile-page.component';
import { QuickSignInPageComponent } from './tools/quick-sign-in-page/quick-sign-in-page.component';

export const routes: Routes = [
  { path: 'account/access-denied', component: AccessDeniedComponent },
  { path: 'account/confirm-email', component: ConfirmEmailComponent },
  { path: 'account/forgot-password', component: ForgotPasswordComponent },
  { path: 'account/login', component: LoginComponent },
  { path: 'account/register', component: RegisterComponent },
  { path: 'account/resend-email-confirmation', component: ResendEmailConfirmationComponent },
  { path: 'account/reset-password', component: ResetPasswordComponent },
  { path: 'admin/notes', component: AdminNotesPageComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'notes', component: NotesPageComponent, canActivate: [authGuard] },
  { path: 'example-page/:title', component: ExamplePageComponent },
  { path: '', component: HomeComponent },
  { path: 'tools/account', component: AccountToolsPageComponent },
  { path: 'profile', component: ProfilePageComponent, canActivate: [authGuard] },
  { path: 'tools/quick-sign-in', component: QuickSignInPageComponent },
];