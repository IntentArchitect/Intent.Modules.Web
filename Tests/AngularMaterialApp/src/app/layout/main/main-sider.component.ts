import { RouterLink, RouterLinkActive } from '@angular/router';
import { Component } from "@angular/core";

@Component({
  selector: 'app-main-sider',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: 'main-sider.component.html',
  styleUrls: ['main-sider.component.scss'],
})
export class MainSiderComponent {
}