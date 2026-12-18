import { MainProfileComponent } from './main-profile.component';
import { Component } from "@angular/core";

@Component({
  selector: 'app-main-header',
  standalone: true,
  imports: [MainProfileComponent],
  templateUrl: 'main-header.component.html',
  styleUrls: ['main-header.component.scss'],
})
export class MainHeaderComponent {
}