import { Component } from '@angular/core';
import { ApiserviceService } from '../../apiservice.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  username = '';
  password = '';
  message = '';

  constructor(private service: ApiserviceService, private router: Router) {}

  login() {
    const data = { username: this.username, password: this.password };

    this.service.login(data).subscribe({
      next:data => {
        localStorage.setItem('authtoken', data.token);
        localStorage.setItem('role', data.role);
        this.router.navigate(['/movies']);
      },
      error: err => {
        this.message = 'Login failed. Please check your credentials.';
      }
    });
  }
}
