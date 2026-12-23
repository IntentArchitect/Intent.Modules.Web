// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";
import { ActivatedRoute, RouterLink } from "@angular/router";
import { MatIconModule } from '@angular/material/icon';

@IntentMerge()
@Component({
  selector: 'app-quarry-details',
  standalone: true,
  imports: [RouterLink, MatIconModule],
  templateUrl: 'quarry-details.component.html',
  styleUrls: ['quarry-details.component.scss'],
})
export class QuarryDetailsComponent implements OnInit {
  quarryId: string = '';

  // @IntentMerge
  constructor(private route: ActivatedRoute) {
  }

  @IntentMerge()
  ngOnInit(): void {
    const quarryId = this.route.snapshot.paramMap.get('quarryId');
    if (!quarryId) {
      throw new Error("Expected 'quarryId' not supplied");
    }
    this.quarryId = quarryId;
  }
}