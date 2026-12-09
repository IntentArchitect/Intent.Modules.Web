import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { PortalHeaderComponent } from './portal-header.component';
import { PortalSiderComponent } from './portal-sider.component';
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
    MatIconModule,    
    MatButtonModule,    
    PortalHeaderComponent,    
    PortalSiderComponent,
  ],
})
export class PortalLayout {
}