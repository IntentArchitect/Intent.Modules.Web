// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit, inject } from "@angular/core";
import { ThemeService } from './../../theme/theme.service';
import { RouterLink } from "@angular/router";
import { MatIconModule } from '@angular/material/icon';

@IntentMerge()
@Component({
  selector: 'app-register',
  standalone: true,
  imports: [RouterLink, MatIconModule],
  templateUrl: 'register.component.html',
  styleUrls: ['register.component.scss'],
})
export class RegisterComponent implements OnInit {
  readonly theme = inject(ThemeService);
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}