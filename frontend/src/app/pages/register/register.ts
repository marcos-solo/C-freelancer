import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { RegisterRequest } from '../../models/auth.models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  model: RegisterRequest = {
    username: '',
    email: '',
    password: '',
    displayName: '',
    role: 'Client'
  };

  error = signal<string | null>(null);
  loading = signal(false);

  constructor(private auth: AuthService, private router: Router) { }

  register(): void {
    this.error.set(null);
    this.loading.set(true);

    this.auth.register(this.model).subscribe({
      next: () => {
        this.loading.set(false);
        // Auto-login after successful registration
        this.auth.login({ username: this.model.username, password: this.model.password }).subscribe({
          next: () => this.router.navigate(['/projects']),
          error: () => this.router.navigate(['/login'])
        });
      },
      error: err => {
        this.loading.set(false);
        const errors = err?.error;
        if (Array.isArray(errors)) {
          this.error.set(errors.map((e: any) => e.description ?? e.code).join(', '));
        } else {
          this.error.set(typeof errors === 'string' ? errors : 'Registration failed.');
        }
      }
    });
  }
}
