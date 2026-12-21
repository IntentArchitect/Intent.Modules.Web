import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { PublicFooterComponent } from './public-footer.component';
import { PublicHeaderComponent } from './public-header.component';
import { Component, OnInit } from "@angular/core";
import { RouterOutlet, RouterLink } from "@angular/router";

@IntentMerge()
@Component({
  selector: 'app-public',
  standalone: true,
  templateUrl: 'public.component.html',
  styleUrls: ['public.component.scss'],
  imports: [
    RouterOutlet,    
    RouterLink,    
    MatSidenavModule,    
    MatToolbarModule,    
    PublicHeaderComponent,    
    PublicFooterComponent,
  ],
})
export class PublicLayout {
}