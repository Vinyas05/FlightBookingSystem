import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, Router } from '@angular/router';
import { AuthService } from './core/services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'Traavellio';

  constructor(private authService: AuthService, public router: Router) {}

  isLoggedIn() {
    return this.authService.isLoggedIn();
  }

  isAdmin() {
    const user = this.authService.getUser();
    return user && (user.role === 'Admin' || user.Role === 'Admin');
  }

  isLandingPage() {
    return this.router.url === '/';
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/']);
  }
}
