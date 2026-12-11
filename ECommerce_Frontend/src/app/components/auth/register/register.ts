
import { Component, inject } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../../services/auth.service';
import { RegisterRequest } from '../../../models/register-request.model';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {

  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  registerForm: FormGroup;

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  constructor() {
    this.registerForm = this.fb.group({
      name: ['', [
        Validators.required,
        Validators.minLength(2),
        Validators.maxLength(100)
      ]],

      email: ['', [
        Validators.required,
        Validators.email,
        Validators.maxLength(150)
      ]],

      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(100)
      ]],

      confirmPassword: ['', Validators.required]
    });
  }

  isPasswordMismatch(): boolean {
    return (
      this.registerForm.get('confirmPassword')?.touched === true &&
      this.registerForm.get('password')?.value !==
      this.registerForm.get('confirmPassword')?.value
    );
  }

  onSubmit(): void {

    this.errorMessage = '';
    this.successMessage = '';

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    if (this.isPasswordMismatch()) {
      this.errorMessage = 'Passwords do not match.';
      return;
    }

    const { confirmPassword, ...registrationData } =
      this.registerForm.value;

    const request: RegisterRequest = registrationData;

    this.isLoading = true;

    this.authService.register(request).subscribe({

      next: () => {
        this.isLoading = false;
        this.successMessage = 'Registration successful! Please login.';

        this.registerForm.reset();

        this.router.navigate(['/login']);
      },

      error: (error) => {
        this.isLoading = false;

        if (error.status === 409) {
          this.errorMessage = 'This email is already registered.';
        } else if (error.status === 0) {
          this.errorMessage = 'Unable to connect to the server.';
        } else {
          this.errorMessage =
            error.error?.message || 'Registration failed. Please try again.';
        }
      }

    });
  }
}
