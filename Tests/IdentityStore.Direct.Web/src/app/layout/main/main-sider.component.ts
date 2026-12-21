import { RouterLink, RouterLinkActive } from '@angular/router';
import { Component } from "@angular/core";
import { HasRoleDirective } from './../../auth/has-role.directive';

@Component({
  selector: 'app-main-sider',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, HasRoleDirective],
  templateUrl: 'main-sider.component.html',
  styleUrls: ['main-sider.component.scss'],
})
export class MainSiderComponent {
}