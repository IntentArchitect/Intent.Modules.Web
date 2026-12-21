import { inject, Component } from '@angular/core';
import { ThemeService } from './../../theme/theme.service';

@Component({
  selector: 'app-public-header',
  standalone: true,
  imports: [],
  templateUrl: 'public-header.component.html',
  styleUrls: ['public-header.component.scss'],
})
export class PublicHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}