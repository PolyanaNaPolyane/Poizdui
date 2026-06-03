import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface AdminUser {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  registrationDate: string;
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  constructor(private http: HttpClient) { }

  getUsers(): Observable<AdminUser[]> {
    return this.http.get<AdminUser[]>(`${environment.apiBaseUrl}/api/admin/users`);
  }

  deleteUser(id: string): Observable<void> {
    return this.http.delete<void>(`${environment.apiBaseUrl}/api/admin/users/${id}`);
  }

  getStatistics(): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/admin/statistics`);
  }

  createUser(user: any): Observable<AdminUser> {
    return this.http.post<AdminUser>(`${environment.apiBaseUrl}/api/admin/users`, user);
  }

  updateUser(id: string, user: any): Observable<AdminUser> {
    return this.http.put<AdminUser>(`${environment.apiBaseUrl}/api/admin/users/${id}`, user);
  }
}