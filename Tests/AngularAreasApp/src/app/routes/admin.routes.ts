import { Routes } from '@angular/router';
import { authGuard } from './../auth/auth.guard';

export const adminRoutes: Routes = [
  { path: 'reports/usage', loadComponent: () => import('./../admin/reports/usage-report/usage-report.component').then(m => m.UsageReportComponent) },
  { path: 'tenants', loadComponent: () => import('./../admin/tenants/tenants.component').then(m => m.TenantsComponent), canActivate: [authGuard], data: { roles: ['SuperAdmin'] } },
  { path: 'users', loadComponent: () => import('./../admin/users/users.component').then(m => m.UsersComponent) },
  { path: '', loadComponent: () => import('./../admin/admin-dashboard/admin-dashboard.component').then(m => m.AdminDashboardComponent) },
];