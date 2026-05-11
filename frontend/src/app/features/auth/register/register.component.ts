import { Component } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [RouterLink, FormsModule, CommonModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css'
})
export class RegisterComponent {
  username = '';
  email = '';
  password = '';
  confirmPassword = '';

  constructor(private authService: AuthService, private router: Router) {}

  onRegister(event: Event) {
    event.preventDefault();

    if (this.password !== this.confirmPassword) {
      alert('Passwords do not match!');
      return;
    }

    this.authService.register({ 
      username: this.username, 
      email: this.email, 
      password: this.password,
      confirmPassword: this.confirmPassword 
    }).subscribe({
      next: (res) => {
        alert('Account created successfully! Please sign in.');
        this.router.navigate(['/login']);
      },
      error: (err) => {
        alert(err.error || 'Registration failed. Please try again.');
      }
    });
  }
}
