import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private base = 'https://localhost:7050/api'; // your backend base URL
  constructor(private http: HttpClient) { }
  login(username: string, password: string): Observable<{ token: string, role: string }> {
    return this.http.post<{ token: string, role: string }>(`${this.base}/Token`, { username, password }).pipe(
      tap((response) => {
        localStorage.setItem('authtoken', response.token);
        localStorage.setItem('role', response.role);
      })
    );
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('authtoken');
  }

  getRole() {
    return localStorage.getItem('role');
  }

  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  logout() {
    localStorage.removeItem('authtoken');
    localStorage.removeItem('role');
  }
}
