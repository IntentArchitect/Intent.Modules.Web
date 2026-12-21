import { Routes } from '@angular/router';
import { AdminDashboardComponent } from './../admin/admin-dashboard/admin-dashboard.component';
import { UsageReportComponent } from './../admin/reports/usage-report/usage-report.component';
import { TenantsComponent } from './../admin/tenants/tenants.component';
import { UsersComponent } from './../admin/users/users.component';

export const adminRoutes: Routes = [
  { path: 'reports/usage', component: UsageReportComponent },
  { path: 'tenants', component: TenantsComponent },
  { path: 'users', component: UsersComponent },
  { path: '', component: AdminDashboardComponent },
];