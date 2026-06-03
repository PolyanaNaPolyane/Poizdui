import { ChangeDetectorRef, Component, OnInit, AfterViewInit, OnDestroy, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { StepperComponent } from '../shared/components/stepper/stepper';
import { TicketCardComponent, TicketCardData } from '../shared/components/ticket-card/ticket-card';
import { AuthService } from '../auth/auth.service';
import { TrainApiService } from '../shared/services/train-api.service';
import { environment } from '../../environments/environment';
import { firstValueFrom } from 'rxjs';
import { TicketPdfService } from '../shared/services/ticket-pdf.service';
import QRCode from 'qrcode';

declare const paypal: any;

@Component({
  selector: 'app-passenger',
  templateUrl: './passenger.html',
  styleUrl: './passenger.scss',
  imports: [StepperComponent, ReactiveFormsModule, TicketCardComponent],
})
export class PassengerComponent implements OnInit, AfterViewInit, OnDestroy {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly trainApi = inject(TrainApiService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly pdf = inject(TicketPdfService);
  private readonly fb = inject(FormBuilder);

  passengerForm = this.fb.group({
    firstName: ['', [Validators.required, Validators.minLength(2)]],
    lastName: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
  });

  get firstNameCtrl() { return this.passengerForm.controls.firstName; }
  get lastNameCtrl() { return this.passengerForm.controls.lastName; }
  get emailCtrl() { return this.passengerForm.controls.email; }

  formSubmitted = false;

  from = '';
  to = '';
  date = '';
  wagonNumber = 0;
  seat = 0;
  price = 0;
  routeNumber = '';
  trainName = '';
  trainNumber = '';

  trainId = '';
  wagonId = '';
  departureAt = '';
  arrivalAt = '';

  paypalError: string | null = null;
  paymentSuccess = false;

  confirmedQrCode: string | null = null;
  confirmedTicketId: string | null = null;

  private pendingTicketId: string | null = null;

  ngOnInit(): void {
    if (this.authService.isLoggedIn) {
      const claims = this.authService.identityClaims;
      this.passengerForm.patchValue({
        email: (claims['email'] as string) ?? '',
        firstName: (claims['given_name'] as string) ?? '',
        lastName: (claims['family_name'] as string) ?? '',
      });
    }

    this.route.queryParams.subscribe(params => {
      this.trainId = params['trainId'] ?? '';
      this.wagonId = params['wagonId'] ?? '';
      this.departureAt = params['departureAt'] ?? '';
      this.arrivalAt = params['arrivalAt'] ?? '';

      this.from = params['from'] ?? '';
      this.to = params['to'] ?? '';
      this.date = params['date'] ?? '';
      this.wagonNumber = +(params['wagon'] ?? 0);
      this.seat = +(params['seat'] ?? 0);
      this.price = +(params['price'] ?? 0);
      this.routeNumber = params['route'] ?? '';
      this.trainName = params['trainName'] ?? '';

      const match = this.trainName.match(/\s(\d+[А-ЯA-ZҐЄІЇа-яa-zґєіїё]*)$/u);
      this.trainNumber = match ? match[1] : '';
    });
  }

  ngAfterViewInit(): void {
    this.loadPayPalScript()
      .then(() => this.renderPayPalButtons())
      .catch(() => {
        this.paypalError = 'Не вдалося завантажити платіжний модуль. Перезавантажте сторінку.';
        this.cdr.detectChanges();
      });
  }

  ngOnDestroy(): void {
    const container = document.getElementById('paypal-button-container');
    if (container) container.innerHTML = '';
  }

  get confirmedTicketData(): TicketCardData {
    return {
      from: this.from,
      to: this.to,
      departureAt: this.departureAt,
      arrivalAt: this.arrivalAt,
      trainName: this.trainName,
      wagonNumber: this.wagonNumber,
      seatNumber: this.seat,
      routeNumber: this.routeNumber,
      price: this.price,
    };
  }

  async downloadConfirmedPdf(): Promise<void> {
    await this.pdf.downloadFromElement(
      'confirmed-ticket-card',
      `ticket-${this.routeNumber}-${(this.confirmedTicketId ?? 'new').slice(0, 8)}.pdf`,
    );
  }

  goBack(): void {
    this.router.navigate(['/seats'], {
      queryParams: {
        trainId: this.trainId,
        from: this.from,
        to: this.to,
        date: this.route.snapshot.queryParamMap.get('rawDate') ?? this.date,
        trainName: this.trainName,
        departureAt: this.departureAt,
        arrivalAt: this.arrivalAt,
        price: this.price,
        route: this.routeNumber,
      },
    });
  }

  private loadPayPalScript(): Promise<void> {
    return new Promise((resolve, reject) => {
      if ((window as any)['paypal']) {
        resolve();
        return;
      }
      if (document.getElementById('paypal-sdk')) {
        const existing = document.getElementById('paypal-sdk')!;
        existing.addEventListener('load', () => resolve());
        existing.addEventListener('error', () => { existing.remove(); reject(new Error('PayPal SDK load error')); });
        return;
      }
      const script = document.createElement('script');
      script.id = 'paypal-sdk';
      script.src = `https://www.paypal.com/sdk/js?client-id=${environment.paypalClientId}&currency=USD&components=buttons&intent=capture&disable-funding=paylater,card,venmo,credit`;
      script.onload = () => resolve();
      script.onerror = () => {
        script.remove();
        reject(new Error('Failed to load PayPal SDK'));
      };
      document.head.appendChild(script);
    });
  }

  private renderPayPalButtons(): void {
    const sdk = (window as any)['paypal'];
    if (!sdk) {
      this.paypalError = 'Не вдалося завантажити платіжний модуль. Перезавантажте сторінку.';
      this.cdr.detectChanges();
      return;
    }

    sdk.Buttons({
      style: { layout: 'vertical', color: 'blue', shape: 'rect', label: 'pay' },

      onClick: (_data: unknown, actions: { resolve: () => Promise<void>; reject: () => Promise<void> }) => {
        this.formSubmitted = true;
        this.cdr.detectChanges();
        if (this.passengerForm.invalid) {
          return actions.reject();
        }
        return actions.resolve();
      },

      createOrder: async () => {
        this.paypalError = null;
        this.cdr.detectChanges();

        const { firstName, lastName, email } = this.passengerForm.value;

        try {
          const reserved = await firstValueFrom(
            this.trainApi.reserveTicket({
              firstName: firstName!.trim(),
              lastName: lastName!.trim(),
              email: email!.trim(),
              trainId: this.trainId,
              trainCarId: this.wagonId,
              seatNumber: this.seat,
              departureAt: this.departureAt,
              price: this.price,
            })
          );
          this.pendingTicketId = reserved.ticketId;
          return reserved.payPalOrderId;
        } catch {
          this.paypalError = 'Не вдалося створити замовлення. Спробуйте ще раз.';
          this.cdr.detectChanges();
          return Promise.reject('Reserve failed');
        }
      },

      onApprove: async (data: { orderID: string }) => {
        try {
          const result = await firstValueFrom(
            this.trainApi.confirmTicket(this.pendingTicketId!, data.orderID)
          );
          this.confirmedTicketId = this.pendingTicketId;
          this.confirmedQrCode = await QRCode.toDataURL(result.qrPayload, { width: 200, margin: 1 });
          this.paymentSuccess = true;
          this.cdr.detectChanges();
          await this.downloadConfirmedPdf();
          setTimeout(() => this.router.navigate(['/']), 5000);
        } catch {
          this.paypalError = 'Оплату отримано, але підтвердження не вдалося. Зверніться до підтримки.';
          this.cdr.detectChanges();
        }
      },

      onCancel: () => {
        if (this.pendingTicketId) {
          this.trainApi.cancelTicket(this.pendingTicketId).subscribe();
          this.pendingTicketId = null;
        }
        this.cdr.detectChanges();
      },

      onError: (_err: unknown) => {
        if (this.pendingTicketId) {
          this.trainApi.cancelTicket(this.pendingTicketId).subscribe();
          this.pendingTicketId = null;
          this.paypalError = 'Помилка оплати. Будь ласка, спробуйте ще раз.';
        }
        this.cdr.detectChanges();
      },
    }).render('#paypal-button-container');
  }
}

