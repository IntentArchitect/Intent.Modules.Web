// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";
import { RouterLink } from "@angular/router";
import { MatIconModule } from '@angular/material/icon';

@IntentMerge()
@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [RouterLink, MatIconModule],
  templateUrl: 'admin-dashboard.component.html',
  styleUrls: ['admin-dashboard.component.scss'],
})
export class AdminDashboardComponent implements OnInit {
  // @IntentMerge
  constructor() {
  }

  @IntentMerge()
  ngOnInit(): void {
  }
}