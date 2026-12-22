import { inject, Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { Router } from '@angular/router';
import { AuthService } from './../../auth/auth.service';

@Component({
  selector: 'app-partner-profile',
  standalone: true,
  imports: [MatButtonModule, MatMenuModule, MatIconModule],
  templateUrl: 'partner-profile.component.html',
  styleUrls: ['partner-profile.component.scss'],
})
export class PartnerProfileComponent {
  auth: AuthService = inject(AuthService);
  private readonly router: Router = inject(Router);

  login(): void {
    this.auth.redirectToLogin(this.router.url);
  }

  logout(): void {
    this.auth.logout();
  }
}