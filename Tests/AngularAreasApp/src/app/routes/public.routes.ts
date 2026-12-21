import { Routes } from '@angular/router';
import { HomeComponent } from './../public/home/home.component';
import { NotFoundComponent } from './../public/not-found/not-found.component';

export const publicRoutes: Routes = [
  { path: '', component: HomeComponent },
  { path: '**', component: NotFoundComponent },
];