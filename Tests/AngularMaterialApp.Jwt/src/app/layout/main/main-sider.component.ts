import { RouterLink, RouterLinkActive } from '@angular/router';
import { HasRoleDirective } from './../../auth/has-role.directive';
import { Component } from "@angular/core";

@Component({
  selector: 'app-main-sider',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, HasRoleDirective],
  templateUrl: 'main-sider.component.html',
  styleUrls: ['main-sider.component.scss'],
})
export class MainSiderComponent {
}