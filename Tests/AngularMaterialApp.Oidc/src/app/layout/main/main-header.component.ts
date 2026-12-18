import { inject, Component } from '@angular/core';
import { ThemeService } from './../../theme/theme.service';
import { MainProfileComponent } from './main-profile.component';

@Component({
  selector: 'app-main-header',
  standalone: true,
  imports: [MainProfileComponent],
  templateUrl: 'main-header.component.html',
  styleUrls: ['main-header.component.scss'],
})
export class MainHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}