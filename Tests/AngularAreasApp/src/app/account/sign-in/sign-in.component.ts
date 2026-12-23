// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit, inject } from "@angular/core";
import { ThemeService } from './../../theme/theme.service';
import { RouterLink } from "@angular/router";
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from './../../auth/auth.service';
import { MatIconModule } from '@angular/material/icon';

@IntentMerge()
@Component({
  selector: 'app-sign-in',
  standalone: true,
  imports: [RouterLink, MatIconModule, MatButtonModule],
  templateUrl: 'sign-in.component.html',
  styleUrls: ['sign-in.component.scss'],
})
export class SignInComponent implements OnInit {
  readonly theme = inject(ThemeService);
  readonly auth = inject(AuthService);
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}