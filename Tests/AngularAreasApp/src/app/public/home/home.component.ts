// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit, inject } from "@angular/core";
import { RouterLink } from "@angular/router";
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from './../../auth/auth.service';

@IntentMerge()
@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, MatIconModule, MatButtonModule],
  templateUrl: 'home.component.html',
  styleUrls: ['home.component.scss'],
})
export class HomeComponent implements OnInit {
  readonly auth = inject(AuthService);

  /** Every Page in the app, by area. `roles` holds the roles its area and the Page require together. */
  readonly areas = [
    {
      name: 'Public area', layout: 'Public Layout', style: 'area-public', pages: [
        { name: 'Home', route: '/', icon: 'home', roles: [] },
        { name: 'Not found', route: '/does-not-exist', icon: 'travel_explore', roles: [] },
      ]
    },
    {
      name: 'Admin area', layout: 'Admin Layout', style: 'area-admin', pages: [
        { name: 'Admin dashboard', route: '/admin', icon: 'dashboard', roles: ['Admin'] },
        { name: 'Users', route: '/admin/users', icon: 'group', roles: ['Admin'] },
        { name: 'Usage report', route: '/admin/reports/usage', icon: 'insights', roles: ['Admin'] },
        { name: 'Tenants', route: '/admin/tenants', icon: 'apartment', roles: ['Admin', 'SuperAdmin'] },
      ]
    },
    {
      name: 'Partner area', layout: 'Partner Layout', style: 'area-partner', pages: [
        { name: 'Carriers', route: '/partner/carriers', icon: 'local_shipping', roles: ['CarrierUser'] },
        { name: 'Quarry details', route: '/partner/quarries/42', icon: 'landscape', roles: ['QuarryUser'] },
      ]
    },
    {
      name: 'Pages on their own', layout: 'No Layout', style: 'area-none', pages: [
        { name: 'Sign in', route: '/account/sign-in', icon: 'login', roles: [] },
        { name: 'Register', route: '/account/register', icon: 'person_add', roles: [] },
        { name: 'Access denied', route: '/account/access-denied', icon: 'lock', roles: [] },
        { name: 'Example page', route: '/example-page/hello', icon: 'category', roles: [] },
      ]
    },
  ];

  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}