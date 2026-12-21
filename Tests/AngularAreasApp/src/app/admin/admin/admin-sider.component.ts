import { RouterLink, RouterLinkActive } from '@angular/router';
import { Component } from "@angular/core";

@Component({
  selector: 'app-admin-sider',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: 'admin-sider.component.html',
  styleUrls: ['admin-sider.component.scss'],
})
export class AdminSiderComponent {
}