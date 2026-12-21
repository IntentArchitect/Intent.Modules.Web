import { Routes } from '@angular/router';
import { CarriersComponent } from './../partner/carriers/carriers.component';
import { QuarryDetailsComponent } from './../partner/quarry-details/quarry-details.component';

export const partnerRoutes: Routes = [
  { path: 'carriers', component: CarriersComponent },
  { path: 'quarries/:quarryId', component: QuarryDetailsComponent },
];