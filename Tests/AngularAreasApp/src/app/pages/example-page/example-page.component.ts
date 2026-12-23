// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { Component, OnInit, inject } from "@angular/core";
import { ThemeService } from './../../theme/theme.service';
import { ActivatedRoute, RouterLink } from "@angular/router";
import { MatIconModule } from '@angular/material/icon';

@IntentMerge()
@Component({
  selector: 'app-example-page',
  standalone: true,
  imports: [RouterLink, MatIconModule],
  templateUrl: 'example-page.component.html',
  styleUrls: ['example-page.component.scss'],
})
export class ExamplePageComponent implements OnInit {
  readonly theme = inject(ThemeService);
  title: string = '';

  // @IntentMerge
  constructor(private route: ActivatedRoute) {
  }

  @IntentMerge()
  ngOnInit(): void {
    const title = this.route.snapshot.paramMap.get('title');
    if (!title) {
      throw new Error("Expected 'title' not supplied");
    }
    this.title = title;
  }
}