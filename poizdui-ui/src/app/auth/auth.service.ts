import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';
import { authConfig } from './auth.config';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private userProfile: Record<string, any> = {};

  constructor(
    private oauthService: OAuthService,
    private router: Router
  ) {}

  async init(): Promise<void> {
    this.oauthService.configure(authConfig);
    await this.oauthService.loadDiscoveryDocumentAndTryLogin();
    this.oauthService.setupAutomaticSilentRefresh();
    if (this.oauthService.hasValidAccessToken()) {
      try {
        this.userProfile = (await this.oauthService.loadUserProfile()) as Record<string, any>;
      } catch {}
    }
  }

  login(): void {
    this.oauthService.initCodeFlow('', { prompt: 'login' });
  }

  logout(): void {
    this.oauthService.logOut();
  }

  get isLoggedIn(): boolean {
    return this.oauthService.hasValidAccessToken();
  }

  get accessToken(): string {
    return this.oauthService.getAccessToken();
  }

  get identityClaims(): Record<string, any> {
    const idClaims = (this.oauthService.getIdentityClaims() as Record<string, any>) ?? {};
    return { ...idClaims, ...this.userProfile };
  }

  getUserRole(): string {
    const claims = this.identityClaims;
    if (!claims) return 'User';

    const roleValue = claims['role'] || claims['roles'];
    const roles: string[] = Array.isArray(roleValue)
      ? roleValue
      : roleValue ? [roleValue] : [];

    if (roles.includes('Admin')) return 'Admin';
    if (roles.includes('Moderator')) return 'Moderator';
    return 'User';
  }

  redirectBasedOnRole(): void {
    const role = this.getUserRole();

    if (role === 'Admin') {
      this.router.navigate(['/admin']);
    } else if (role === 'Moderator') {
      this.router.navigate(['/moderator']);
    } else {
      this.router.navigate(['/']);
    }
  }

  hasAnyRole(expectedRoles: string[]): boolean {
    const claims = this.identityClaims;
    const roleValue = claims?.['role'] || claims?.['roles'];
    const roles: string[] = Array.isArray(roleValue)
      ? roleValue
      : roleValue ? [roleValue] : [];
    return expectedRoles.some(r => roles.includes(r));
  }
}
