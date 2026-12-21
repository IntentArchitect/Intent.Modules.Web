import { inject, Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { RouterLink, Router } from '@angular/router';
import { AuthService } from './../../auth/auth.service';

@Component({
  selector: 'app-main-profile',
  standalone: true,
  imports: [RouterLink, MatButtonModule, MatMenuModule, MatIconModule],
  templateUrl: 'main-profile.component.html',
  styleUrls: ['main-profile.component.scss'],
})
export class MainProfileComponent {
  auth: AuthService = inject(AuthService);
  private readonly router: Router = inject(Router);

  login(): void {
    this.auth.redirectToLogin(this.router.url);
  }

  logout(): void {
    this.auth.logout();
  }
}