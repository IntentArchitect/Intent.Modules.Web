import { Routes } from '@angular/router';
import { ExamplePageComponent } from './pages/example-page/example-page.component';
import { HomeComponent } from './pages/home/home.component';
import { ProductAddPageComponent } from './products/product-add-page/product-add-page.component';
import { ProductDetailsPageComponent } from './products/product-details-page/product-details-page.component';
import { ProductEditPageComponent } from './products/product-edit-page/product-edit-page.component';
import { ProductListPageComponent } from './products/product-list-page/product-list-page.component';

export const routes: Routes = [
  { path: 'example-page/:title', component: ExamplePageComponent },
  { path: '', component: HomeComponent },
  { path: 'products/add', component: ProductAddPageComponent },
  { path: 'products/:id/view', component: ProductDetailsPageComponent },
  { path: 'products/:id/edit', component: ProductEditPageComponent },
  { path: 'products', component: ProductListPageComponent },
];