import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest } from '../models/auth.models';

const STORAGE_KEY = 'freelance_auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = 'http://localhost:8080/api/Auth';

  private readonly _auth = signal<AuthResponse | null>(this.loadFromStorage());

  readonly auth = this._auth.asReadonly();
  readonly isLoggedIn = computed(() => this._auth() !== null);
  readonly role = computed(() => this._auth()?.role ?? null);
  readonly userId = computed(() => this._auth()?.userId ?? null);
  readonly username = computed(() => this._auth()?.username ?? null);

  constructor(private http: HttpClient) { }

  register(req: RegisterRequest) {
    return this.http.post<{ message: string }>(`${this.apiUrl}/register`, req);
  }

  login(req: LoginRequest) {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, req).pipe(
      tap(res => this.setAuth(res))
    );
  }

  logout(): void {
    this._auth.set(null);
    localStorage.removeItem(STORAGE_KEY);
  }

  getToken(): string | null {
    return this._auth()?.token ?? null;
  }

  private setAuth(res: AuthResponse): void {
    this._auth.set(res);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(res));
  }

  private loadFromStorage(): AuthResponse | null {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      return raw ? JSON.parse(raw) as AuthResponse : null;
    } catch {
      return null;
    }
  }
}
