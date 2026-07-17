import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { LoginRequest, RegisterRequest } from '../../core/models/auth.models';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  // Signals
  isRegister = signal(false);
  loading = signal(false);
  error = signal<string | null>(null);
  showPassword = signal(false);
  showRegPassword = signal(false);

  // Forms
  form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  registerForm = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    role: ['Staff', Validators.required]
  });

  // Tab switching
  switchToLogin() {
    this.isRegister.set(false);
    this.error.set(null);
    this.form.reset();
  }

  switchToRegister() {
    this.isRegister.set(true);
    this.error.set(null);
    this.registerForm.reset();
  }

  // Password visibility
  togglePasswordVisibility() {
    this.showPassword.set(!this.showPassword());
  }

  toggleRegPasswordVisibility() {
    this.showRegPassword.set(!this.showRegPassword());
  }

  // Login
  submit() {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.error.set(null);

    const { email, password } = this.form.getRawValue();
    const request: LoginRequest = { email: email!, password: password! };
    
    this.auth.login(request).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => {
        this.error.set(err.error?.message ?? 'Invalid credentials.');
        this.loading.set(false);
      }
    });
  }

  // Register
  submitRegister() {
    if (this.registerForm.invalid) return;
    this.loading.set(true);
    this.error.set(null);

    const { firstName, lastName, email, password, role } = this.registerForm.getRawValue();
    const request: RegisterRequest = {
      firstName: firstName!,
      lastName: lastName!,
      email: email!,
      password: password!,
      role: role!
    };

    this.auth.register(request).subscribe({
      next: () => {
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.error.set(err.error?.message ?? 'Registration failed.');
        this.loading.set(false);
      }
    });
  }
}
