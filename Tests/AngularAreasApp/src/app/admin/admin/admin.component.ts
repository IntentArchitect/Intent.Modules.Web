import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { AdminHeaderComponent } from './admin-header.component';
import { AdminSiderComponent } from './admin-sider.component';
import { Component, OnInit } from "@angular/core";
import { RouterOutlet, RouterLink } from "@angular/router";

@IntentMerge()
@Component({
  selector: 'app-admin',
  standalone: true,
  templateUrl: 'admin.component.html',
  styleUrls: ['admin.component.scss'],
  imports: [
    RouterOutlet,    
    RouterLink,    
    MatSidenavModule,    
    MatToolbarModule,    
    MatIconModule,    
    MatButtonModule,    
    AdminHeaderComponent,    
    AdminSiderComponent,
  ],
})
export class AdminLayout {
}