import { Component, inject, computed } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './shell.html',
  styleUrl: './shell.scss',
})
export class ShellComponent {
  private auth = inject(AuthService);
  currentUser = this.auth.currentUser;
  isAdmin = computed(() => this.auth.hasAnyRole('Admin', 'Manager'));

  logout() { this.auth.logout(); }

}
