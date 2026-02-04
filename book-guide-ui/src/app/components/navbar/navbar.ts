import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthService } from '../../services/auth.service';
import { NotificationsService } from '../../services/notifications.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrls: ['./navbar.css']
})
export class NavbarComponent implements OnInit, OnDestroy {
  isLoggedIn = false;
  userName = '';
  unreadCount = 0;

  private subs = new Subscription();

  constructor(
    private auth: AuthService,
    private notifications: NotificationsService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.subs.add(
      this.notifications.unreadCount$.subscribe(n => this.unreadCount = n ?? 0)
    );

    this.subs.add(
      this.auth.user$.subscribe(user => {
        this.isLoggedIn = !!user?.id;
        this.userName = user?.fullName ?? '';

        if (this.isLoggedIn) {
          const userId = user!.id;
          this.notifications.refreshUnreadCount(userId).subscribe({
            error: () => this.notifications.setUnreadCount(0)
          });
        } else {
          this.notifications.setUnreadCount(0);
        }
      })
    );
  }

  logout(): void {
    this.auth.logout();
    this.notifications.setUnreadCount(0);
    this.router.navigateByUrl('/login');
  }

  ngOnDestroy(): void {
    this.subs.unsubscribe();
  }
}
