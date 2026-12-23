// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";
import { RouterLink } from "@angular/router";
import { MatIconModule } from '@angular/material/icon';

@IntentMerge()
@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [RouterLink, MatIconModule],
  templateUrl: 'not-found.component.html',
  styleUrls: ['not-found.component.scss'],
})
export class NotFoundComponent implements OnInit {
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}