import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { MainHeaderComponent } from './main-header.component';
import { MainSiderComponent } from './main-sider.component';
import { Component, OnInit } from "@angular/core";
import { RouterOutlet, RouterLink } from "@angular/router";

@IntentMerge()
@Component({
  selector: 'app-main',
  standalone: true,
  templateUrl: 'main.component.html',
  styleUrls: ['main.component.scss'],
  imports: [
    RouterOutlet,    
    RouterLink,    
    MatSidenavModule,    
    MatToolbarModule,    
    MatIconModule,    
    MatButtonModule,    
    MainHeaderComponent,    
    MainSiderComponent,
  ],
})
export class MainLayout {
}