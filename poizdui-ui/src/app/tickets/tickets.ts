import { Component, inject, OnInit } from '@angular/core';
import { TrainApiService, UserTicketDto } from '../shared/services/train-api.service';
import { TicketCardComponent } from '../shared/components/ticket-card/ticket-card';
import { TicketPdfService } from '../shared/services/ticket-pdf.service';
import QRCode from 'qrcode';

@Component({
  selector: 'app-tickets',
  templateUrl: './tickets.html',
  styleUrl: './tickets.scss',
  imports: [TicketCardComponent],
})
export class TicketsComponent implements OnInit {
  private api = inject(TrainApiService);
  private pdf = inject(TicketPdfService);

  tickets: UserTicketDto[] = [];
  qrCodes: Record<string, string> = {};
  loading = true;
  error = false;

  ngOnInit(): void {
    this.api.getUserTickets().subscribe({
      next: async (data) => {
        this.tickets = data;
        this.loading = false;
        for (const ticket of data) {
          this.qrCodes[ticket.id] = await QRCode.toDataURL(ticket.qrPayload, { width: 160, margin: 1 });
        }
      },
      error: () => {
        this.error = true;
        this.loading = false;
      },
    });
  }

  async downloadPdf(ticket: UserTicketDto): Promise<void> {
    await this.pdf.downloadFromElement(
      `ticket-${ticket.id}`,
      `ticket-${ticket.routeNumber}-${ticket.id.slice(0, 8)}.pdf`,
      '.ticket-actions',
    );
  }

  addToGoogleWallet(ticket: UserTicketDto): void {
    this.api.getGoogleWalletUrl(ticket.id).subscribe({
      next: ({ url }) => window.open(url, '_blank'),
      error: () => alert('Не вдалося отримати посилання для Google Wallet. Спробуйте пізніше.'),
    });
  }
}

