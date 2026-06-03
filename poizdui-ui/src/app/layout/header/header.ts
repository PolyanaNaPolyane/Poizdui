import { Component, ElementRef, HostListener, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../auth/auth.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.html',
  styleUrl: './header.scss',
  imports: [RouterLink],
})
export class HeaderComponent implements OnInit {
  auth = inject(AuthService);
  private elRef = inject(ElementRef);

  userName = '';
  userInitials = '';
  dropdownOpen = false;

  ngOnInit(): void {
    const claims = this.auth.identityClaims;
    const first: string = claims?.['given_name'] ?? '';
    const last: string = claims?.['family_name'] ?? '';
    this.userName = `${first} ${last}`.trim() || (claims?.['name'] ?? '');
    this.userInitials = ((first[0] ?? '') + (last[0] ?? '')).toUpperCase() || '?';
  }

  toggleDropdown(): void {
    this.dropdownOpen = !this.dropdownOpen;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this.elRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
    }
  }
}
