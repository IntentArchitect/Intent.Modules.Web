import { inject, Component } from '@angular/core';
import { ThemeService } from './../../theme/theme.service';
import { PublicProfileComponent } from './public-profile.component';

@Component({
  selector: 'app-public-header',
  standalone: true,
  imports: [PublicProfileComponent],
  templateUrl: 'public-header.component.html',
  styleUrls: ['public-header.component.scss'],
})
export class PublicHeaderComponent {
  theme: ThemeService = inject(ThemeService);
}