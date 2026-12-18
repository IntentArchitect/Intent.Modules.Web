import { Routes } from '@angular/router';
import { AccessDeniedComponent } from './account/access-denied/access-denied.component';
import { authGuard } from './auth/auth.guard';
import { ExamplePageComponent } from './pages/example-page/example-page.component';
import { HomeComponent } from './pages/home/home.component';
import { ProductsAdminPageComponent } from './products/products-admin-page/products-admin-page.component';

export const routes: Routes = [
  { path: 'account/access-denied', component: AccessDeniedComponent },
  { path: 'example-page/:title', component: ExamplePageComponent },
  { path: '', component: HomeComponent },
  { path: 'products-admin', component: ProductsAdminPageComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
];