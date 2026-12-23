// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";

@IntentMerge()
@Component({
  selector: 'app-register',
  standalone: true,
  templateUrl: 'register.component.html',
  styleUrls: ['register.component.scss'],
})
export class RegisterComponent implements OnInit {
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}