import { Routes } from '@angular/router';

export const publicRoutes: Routes = [
  { path: '', loadComponent: () => import('./../public/home/home.component').then(m => m.HomeComponent) },
  { path: '**', loadComponent: () => import('./../public/not-found/not-found.component').then(m => m.NotFoundComponent) },
];