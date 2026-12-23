import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { Component } from "@angular/core";
import { HasRoleDirective } from './../../auth/has-role.directive';

@Component({
  selector: 'app-admin-sider',
  standalone: true,
  imports: [MatIconModule, RouterLink, RouterLinkActive, HasRoleDirective],
  templateUrl: 'admin-sider.component.html',
  styleUrls: ['admin-sider.component.scss'],
})
export class AdminSiderComponent {
}