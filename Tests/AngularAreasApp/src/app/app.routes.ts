import { Routes } from '@angular/router';
import { RegisterComponent } from './account/register/register.component';
import { SignInComponent } from './account/sign-in/sign-in.component';
import { ExamplePageComponent } from './pages/example-page/example-page.component';
import { adminAreaProviders } from './routes/admin.providers';
import { partnerAreaProviders } from './routes/partner.providers';
import { publicAreaProviders } from './routes/public.providers';
import { AccessDeniedComponent } from './account/access-denied/access-denied.component';
import { authGuard } from './auth/auth.guard';

export const routes: Routes = [
  { path: 'account/access-denied', component: AccessDeniedComponent },
  { path: 'account/register', component: RegisterComponent },
  { path: 'account/sign-in', component: SignInComponent },
  { path: 'example-page/:title', component: ExamplePageComponent },
  { path: 'admin', loadComponent: () => import('./admin/admin/admin.component').then(m => m.AdminLayout), loadChildren: () => import('./routes/admin.routes').then(m => m.adminRoutes), providers: adminAreaProviders, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'partner', loadComponent: () => import('./partner/partner/partner.component').then(m => m.PartnerLayout), loadChildren: () => import('./routes/partner.routes').then(m => m.partnerRoutes), providers: partnerAreaProviders, canMatch: [(_route, segments) => segments.length > 1] },
  { path: '', loadComponent: () => import('./public/public/public.component').then(m => m.PublicLayout), loadChildren: () => import('./routes/public.routes').then(m => m.publicRoutes), providers: publicAreaProviders },
];