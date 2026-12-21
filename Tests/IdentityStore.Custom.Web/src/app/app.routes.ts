import { Routes } from '@angular/router';
import { authGuard } from './auth/auth.guard';
import { NoAccessPageComponent } from './identity/no-access-page/no-access-page.component';
import { RecoverPageComponent } from './identity/recover-page/recover-page.component';
import { SignInPageComponent } from './identity/sign-in-page/sign-in-page.component';
import { SignUpPageComponent } from './identity/sign-up-page/sign-up-page.component';
import { VerifyEmailPageComponent } from './identity/verify-email-page/verify-email-page.component';
import { AdminNotesPageComponent } from './notes/admin-notes-page/admin-notes-page.component';
import { NotesPageComponent } from './notes/notes-page/notes-page.component';
import { ExamplePageComponent } from './pages/example-page/example-page.component';
import { HomeComponent } from './pages/home/home.component';

export const routes: Routes = [
  { path: 'no-access', component: NoAccessPageComponent },
  { path: 'recover', component: RecoverPageComponent },
  { path: 'sign-in', component: SignInPageComponent },
  { path: 'sign-up', component: SignUpPageComponent },
  { path: 'verify-email', component: VerifyEmailPageComponent },
  { path: 'admin/notes', component: AdminNotesPageComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'notes', component: NotesPageComponent, canActivate: [authGuard] },
  { path: 'example-page/:title', component: ExamplePageComponent },
  { path: '', component: HomeComponent },
];