import { inject, Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { HasRoleDirective } from './../../auth/has-role.directive';
import { MatIconModule } from '@angular/material/icon';
import { ThemeService } from './../../theme/theme.service';
import { PublicProfileComponent } from './public-profile.component';

@Component({
  selector: 'app-public-header',
  standalone: true,
  imports: [MatIconModule, RouterLink, RouterLinkActive, HasRoleDirective, PublicProfileComponent],
  templateUrl: 'public-header.component.html',
  styleUrls: ['public-header.component.scss'],
})
export class PublicHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}