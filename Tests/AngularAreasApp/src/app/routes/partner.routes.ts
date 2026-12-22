import { Routes } from '@angular/router';
import { CarriersComponent } from './../partner/carriers/carriers.component';
import { QuarryDetailsComponent } from './../partner/quarry-details/quarry-details.component';
import { authGuard } from './../auth/auth.guard';

export const partnerRoutes: Routes = [
  { path: 'carriers', component: CarriersComponent, canActivate: [authGuard], data: { roles: ['CarrierUser'] } },
  { path: 'quarries/:quarryId', component: QuarryDetailsComponent, canActivate: [authGuard], data: { roles: ['QuarryUser'] } },
];