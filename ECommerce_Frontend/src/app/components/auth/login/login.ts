
import { Component, inject } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../../services/auth.service';
import { TokenService } from '../../../services/token.service';
import { LoginRequest } from '../../../models/login-request.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private tokenService = inject(TokenService);
  private router = inject(Router);

  loginForm: FormGroup;

  errorMessage = '';
  isLoading = false;

  constructor() {
    this.loginForm = this.fb.group({
      email: ['', [
        Validators.required,
        Validators.email,
        Validators.maxLength(150)
      ]],
      password: ['', Validators.required]
    });
  }

  onSubmit(): void {
    this.errorMessage = '';

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const request: LoginRequest = this.loginForm.value;

    this.isLoading = true;

    this.authService.login(request).subscribe({
      next: (response) => {
  this.isLoading = false;

  this.tokenService.saveToken(response.token);
  this.tokenService.saveRole(response.role);

  if (response.role === 'Admin') {
    this.router.navigate(['/categories']);
  } else if (response.role === 'Customer') {
    this.router.navigate(['/products']);
  } else {
    this.errorMessage = 'Invalid user role.';
    this.tokenService.removeToken();
  }
},

      error: (error) => {
        this.isLoading = false;

        if (error.status === 401) {
          this.errorMessage = 'Invalid email or password.';
        } else if (error.status === 0) {
          this.errorMessage = 'Unable to connect to the server.';
        } else {
          this.errorMessage =
            error.error?.message || 'Login failed. Please try again.';
        }
      }
    });
  }
}
