import { Component, OnInit, inject } from '@angular/core';
import { AuthService } from '../auth/auth.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router'; 
import { AdminService, AdminUser } from './admin.service';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin.html',
  styleUrl: './admin.scss',
})
export class AdminComponent implements OnInit {
  users: AdminUser[] = [];
  statistics: any[] = [];
  private authService = inject(AuthService);
  activeTab: string = 'users';

  isEditMode: boolean = false;
  selectedUser: AdminUser | null = null;

  userForm = {
    firstName: '',
    lastName: '',
    email: '',
    password: ''
  };

  constructor(
    private adminService: AdminService
  ) {}

  ngOnInit(): void {
    this.loadUsers();
    this.loadStatistics();
  }

  loadUsers(): void {
    this.adminService.getUsers().subscribe({
      next: (data) => this.users = data,
      error: (err) => console.error('Помилка завантаження користувачів:', err)
    });
  }

  loadStatistics(): void {
    this.adminService.getStatistics().subscribe({
      next: (data) => this.statistics = data,
      error: (err) => console.error('Помилка завантаження статистики:', err)
    });
  }

  onEditUser(user: AdminUser): void {
    this.isEditMode = true;
    this.selectedUser = user;
    this.userForm = {
      firstName: user.firstName,
      lastName: user.lastName,
      email: user.email,
      password: ''
    };
  }

  onSaveUser(): void {
    if (this.isEditMode && this.selectedUser) {
      this.adminService.updateUser(this.selectedUser.id, this.userForm).subscribe({
        next: (updatedUser) => {
          this.users = this.users.map(u => u.id === updatedUser.id ? updatedUser : u);
          this.onCancelEdit();
        },
        error: (err) => {
          const serverErrors = err?.error?.errors;
          if (Array.isArray(serverErrors)) {
            alert(serverErrors.join('\n'));
          } else {
            alert('Помилка при оновленні користувача.');
          }
        }
      });
    } else {
      this.adminService.createUser(this.userForm).subscribe({
        next: (newUser) => {
          this.users.push(newUser);
          this.onCancelEdit();
        },
        error: (err) => {
          const serverErrors = err?.error?.errors;
          if (Array.isArray(serverErrors)) {
            alert(serverErrors.join('\n'));
          } else {
            alert('Помилка при створенні користувача.');
          }
        }
      });
    }
  }

  onCancelEdit(): void {
    this.isEditMode = false;
    this.selectedUser = null;
    this.userForm = { firstName: '', lastName: '', email: '', password: '' };
  }

  onDeleteUser(user: any): void {
    const confirmDelete = confirm(`Ви справді хочете видалити користувача з Email [ ${user.email} ]?`);
  
    if (confirmDelete) {
      this.adminService.deleteUser(user.id).subscribe({
        next: () => {
          this.loadUsers(); 
        },
        error: (err) => {
          console.error('Помилка при видаленні:', err);
        }
      });
    }
  }

  onLogout(): void {
    this.authService.logout();
  }
}