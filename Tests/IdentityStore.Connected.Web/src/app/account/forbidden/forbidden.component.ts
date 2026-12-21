// @IntentMergeFile()
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { RouterLink } from '@angular/router';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-forbidden',
  standalone: true,
  imports: [RouterLink, MatCardModule, MatButtonModule],
  templateUrl: 'forbidden.component.html',
  styleUrls: ['forbidden.component.scss'],
})
export class ForbiddenComponent implements OnInit {
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}