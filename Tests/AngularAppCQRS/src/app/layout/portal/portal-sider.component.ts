import { RouterLink, RouterLinkActive } from '@angular/router';
import { Component } from "@angular/core";

@Component({
  selector: 'app-portal-sider',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: 'portal-sider.component.html',
  styleUrls: ['portal-sider.component.scss'],
})
export class PortalSiderComponent {
}