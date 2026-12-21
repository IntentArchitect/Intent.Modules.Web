import { inject, Component } from '@angular/core';
import { ThemeService } from './../../theme/theme.service';

@Component({
  selector: 'app-partner-header',
  standalone: true,
  imports: [],
  templateUrl: 'partner-header.component.html',
  styleUrls: ['partner-header.component.scss'],
})
export class PartnerHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}