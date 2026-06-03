import { Routes } from '@angular/router';
import { AuthCallbackComponent } from './auth/callback/auth-callback';
import { HomeComponent } from './home/home';
import { SearchResultsComponent } from './search-results/search-results';
import { SeatSelectionComponent } from './seat-selection/seat-selection';
import { PassengerComponent } from './passenger/passenger';
import { ProfileComponent } from './profile/profile';
import { TicketsComponent } from './tickets/tickets';
import { authGuard } from './auth/auth.guard';
import { rolesGuard } from './auth/roles.guard';
import { passengerGuard } from './auth/passenger.guard';
import { AdminComponent } from './admin/admin';
import { ModeratorComponent } from './moderator/moderator';

export const routes: Routes = [
  { path: '', component: HomeComponent, canActivate: [passengerGuard] },
  { path: 'profile', component: ProfileComponent, canActivate: [authGuard, passengerGuard] },
  { path: 'tickets', component: TicketsComponent, canActivate: [authGuard, passengerGuard] },
  { path: 'search-results', component: SearchResultsComponent, canActivate: [passengerGuard] },
  { path: 'seats', component: SeatSelectionComponent, canActivate: [passengerGuard] },
  { path: 'passenger', component: PassengerComponent, canActivate: [passengerGuard] },
  { path: 'callback', component: AuthCallbackComponent },
  { path: 'admin', component: AdminComponent, canActivate: [authGuard, rolesGuard], data: { expectedRoles: ['Admin'] } },
  { path: 'moderator', component: ModeratorComponent, canActivate: [authGuard, rolesGuard], data: { expectedRoles: ['Moderator'] } },
  { path: '**', redirectTo: '' },
];
