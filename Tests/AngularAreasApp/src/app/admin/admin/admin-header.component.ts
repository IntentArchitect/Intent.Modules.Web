import { inject, Component } from '@angular/core';
import { ThemeService } from './../../theme/theme.service';

@Component({
  selector: 'app-admin-header',
  standalone: true,
  imports: [],
  templateUrl: 'admin-header.component.html',
  styleUrls: ['admin-header.component.scss'],
})
export class AdminHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}