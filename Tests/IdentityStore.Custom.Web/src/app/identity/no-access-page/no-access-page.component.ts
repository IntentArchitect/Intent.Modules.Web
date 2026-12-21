// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-no-access-page',
  standalone: true,
  templateUrl: 'no-access-page.component.html',
  styleUrls: ['no-access-page.component.scss'],
})
export class NoAccessPageComponent implements OnInit {
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}