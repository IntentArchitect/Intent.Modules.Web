import { Routes } from '@angular/router';
import { ExamplePageComponent } from './pages/example-page/example-page.component';
import { HomeComponent } from './pages/home/home.component';
import { AboutPageComponent } from './products/about-page/about-page.component';
import { ProductDetailsPageComponent } from './products/product-details-page/product-details-page.component';
import { ProductsPageComponent } from './products/products-page/products-page.component';
import { NotFoundComponent } from './pages/not-found/not-found.component';

export const routes: Routes = [
  { path: 'example-page/:title', component: ExamplePageComponent },
  { path: 'about-page', component: AboutPageComponent },
  { path: 'products/:id', component: ProductDetailsPageComponent },
  { path: 'products', component: ProductsPageComponent },
  { path: '', component: HomeComponent },
  { path: '**', component: NotFoundComponent },
];