import { Routes } from '@angular/router';
import { authGuard } from './../auth/auth.guard';

export const partnerRoutes: Routes = [
  { path: 'carriers', loadComponent: () => import('./../partner/carriers/carriers.component').then(m => m.CarriersComponent), canActivate: [authGuard], data: { roles: ['CarrierUser'] } },
  { path: 'quarries/:quarryId', loadComponent: () => import('./../partner/quarry-details/quarry-details.component').then(m => m.QuarryDetailsComponent), canActivate: [authGuard], data: { roles: ['QuarryUser'] } },
];