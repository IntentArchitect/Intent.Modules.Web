// @IntentMergeFile()
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit, inject } from "@angular/core";
import { ThemeService } from './../../theme/theme.service';
import { MatCardModule } from '@angular/material/card';

@IntentMerge()
@Component({
  selector: 'app-access-denied',
  standalone: true,
  imports: [RouterLink, MatCardModule, MatButtonModule, MatIconModule],
  templateUrl: 'access-denied.component.html',
  styleUrls: ['access-denied.component.scss'],
})
export class AccessDeniedComponent implements OnInit {
  readonly theme = inject(ThemeService);
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}