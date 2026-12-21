// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit } from "@angular/core";
import { ActivatedRoute } from "@angular/router";

@IntentMerge()
@Component({
  selector: 'app-quarry-details',
  standalone: true,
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