// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-not-found',
  standalone: true,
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