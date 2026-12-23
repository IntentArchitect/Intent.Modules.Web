import { inject, Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { HasRoleDirective } from './../../auth/has-role.directive';
import { MatIconModule } from '@angular/material/icon';
import { ThemeService } from './../../theme/theme.service';
import { PartnerProfileComponent } from './partner-profile.component';

@Component({
  selector: 'app-partner-header',
  standalone: true,
  imports: [MatIconModule, RouterLink, RouterLinkActive, HasRoleDirective, PartnerProfileComponent],
  templateUrl: 'partner-header.component.html',
  styleUrls: ['partner-header.component.scss'],
})
export class PartnerHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}