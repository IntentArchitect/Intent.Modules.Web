import { BreakpointObserver } from '@angular/cdk/layout';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { AdminHeaderComponent } from './admin-header.component';
import { AdminSiderComponent } from './admin-sider.component';
import { Component, OnInit, inject } from "@angular/core";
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
  /** On a narrow screen the menu opens over the Page instead of beside it. */
  readonly narrow = toSignal(
    inject(BreakpointObserver).observe('(max-width: 760px)').pipe(map(state => state.matches)),
    { initialValue: false });
}