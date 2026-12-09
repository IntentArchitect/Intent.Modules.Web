import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { PortalFooterComponent } from './portal-footer.component';
import { PortalHeaderComponent } from './portal-header.component';
import { Component, OnInit } from "@angular/core";
import { RouterOutlet, RouterLink } from "@angular/router";

@IntentMerge()
@Component({
  selector: 'app-portal',
  standalone: true,
  templateUrl: 'portal.component.html',
  styleUrls: ['portal.component.scss'],
  imports: [
    RouterOutlet,    
    RouterLink,    
    MatSidenavModule,    
    MatToolbarModule,    
    PortalHeaderComponent,    
    PortalFooterComponent,
  ],
})
export class PortalLayout {
}