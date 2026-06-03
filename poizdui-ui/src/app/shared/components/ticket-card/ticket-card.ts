import { Component, EventEmitter, Input, Output } from '@angular/core';

export interface TicketCardData {
  from: string;
  to: string;
  departureAt: string;
  arrivalAt?: string;
  trainName: string;
  wagonNumber: number;
  seatNumber: number;
  routeNumber: string;
  price: number;
}

@Component({
  selector: 'app-ticket-card',
  templateUrl: './ticket-card.html',
  styleUrl: './ticket-card.scss',
})
export class TicketCardComponent {
  @Input({ required: true }) ticket!: TicketCardData;
  @Input() qrCode: string | null = null;
  @Input() showActions = true;
  @Output() downloadClicked = new EventEmitter<void>();
  @Output() googleWalletClicked = new EventEmitter<void>();

  onGoogleWalletClick() {
    this.googleWalletClicked.emit();
  }

  formatTime(iso: string): string {
    return new Date(iso).toLocaleTimeString('uk-UA', { hour: '2-digit', minute: '2-digit', hour12: false });
  }

  formatDate(iso: string): string {
    return new Date(iso).toLocaleDateString('uk-UA', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }
}
