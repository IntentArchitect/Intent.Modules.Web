import { inject, Component } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { ThemeService } from './../../theme/theme.service';
import { AdminProfileComponent } from './admin-profile.component';

@Component({
  selector: 'app-admin-header',
  standalone: true,
  imports: [MatIconModule, AdminProfileComponent],
  templateUrl: 'admin-header.component.html',
  styleUrls: ['admin-header.component.scss'],
})
export class AdminHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}