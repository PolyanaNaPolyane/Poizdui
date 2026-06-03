import { Component, inject, OnInit } from '@angular/core';
import { AuthService } from '../auth/auth.service';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.html',
  styleUrl: './profile.scss',
  imports: [],
})
export class ProfileComponent implements OnInit {
  private auth = inject(AuthService);

  firstName = '';
  lastName = '';
  email = '';
  initials = '';

  ngOnInit(): void {
    const claims = this.auth.identityClaims;
    this.firstName = (claims?.['given_name'] as string) ?? '';
    this.lastName = (claims?.['family_name'] as string) ?? '';
    this.email = (claims?.['email'] as string) ?? '';
    this.initials = ((this.firstName[0] ?? '') + (this.lastName[0] ?? '')).toUpperCase() || '?';
  }

  get fullName(): string {
    return `${this.firstName} ${this.lastName}`.trim();
  }
}
