import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { User } from './models';

interface AuthResponse {
  token: string;
  user: User;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly baseUrl = 'http://localhost:5062/api';
  private readonly tokenKey = 'todo.auth.token';
  private readonly userKey = 'todo.auth.user';
  private user: User | null = this.readUser();

  constructor(private http: HttpClient) {}

  get currentUser(): User | null {
    return this.user;
  }

  get token(): string | null {
    return sessionStorage.getItem(this.tokenKey);
  }

  login(email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/auth/login`, { email, password })
      .pipe(tap(response => this.saveSession(response)));
  }

  register(name: string, email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/auth/register`, { name, email, password })
      .pipe(tap(response => this.saveSession(response)));
  }

  logout(): void {
    sessionStorage.removeItem(this.tokenKey);
    sessionStorage.removeItem(this.userKey);
    this.user = null;
  }

  private saveSession(response: AuthResponse): void {
    sessionStorage.setItem(this.tokenKey, response.token);
    sessionStorage.setItem(this.userKey, JSON.stringify(response.user));
    this.user = response.user;
  }

  private readUser(): User | null {
    const stored = sessionStorage.getItem(this.userKey);
    if (!stored) return null;

    try {
      return JSON.parse(stored) as User;
    } catch {
      sessionStorage.removeItem(this.userKey);
      sessionStorage.removeItem(this.tokenKey);
      return null;
    }
  }
}
