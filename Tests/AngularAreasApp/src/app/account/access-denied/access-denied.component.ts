// @IntentMergeFile()
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { RouterLink } from '@angular/router';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-access-denied',
  standalone: true,
  imports: [RouterLink, MatCardModule, MatButtonModule],
  templateUrl: 'access-denied.component.html',
  styleUrls: ['access-denied.component.scss'],
})
export class AccessDeniedComponent implements OnInit {
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}