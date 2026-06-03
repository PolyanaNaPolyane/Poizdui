import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { StepperComponent } from '../shared/components/stepper/stepper';
import { BookingPanelComponent } from './components/booking-panel/booking-panel';
import { TrainReviewsComponent } from './components/train-reviews/train-reviews';
import { PlatzkartSeatMapComponent } from './components/seat-maps/platzkart-seat-map/platzkart-seat-map';
import { CoupeSeatMapComponent } from './components/seat-maps/coupe-seat-map/coupe-seat-map';
import { LuxSeatMapComponent } from './components/seat-maps/lux-seat-map/lux-seat-map';
import { SeatingSeatMapComponent } from './components/seat-maps/seating-seat-map/seating-seat-map';
import { TrainResult } from '../shared/models/train.model';
import { WagonInfo, WAGON_TYPE_LABELS } from '../shared/models/wagon.model';
import { TrainApiService } from '../shared/services/train-api.service';

@Component({
  selector: 'app-seat-selection',
  templateUrl: './seat-selection.html',
  styleUrl: './seat-selection.scss',
  imports: [
    DatePipe,
    StepperComponent,
    BookingPanelComponent,
    TrainReviewsComponent,
    PlatzkartSeatMapComponent,
    CoupeSeatMapComponent,
    LuxSeatMapComponent,
    SeatingSeatMapComponent,
  ],
})
export class SeatSelectionComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private trainApi = inject(TrainApiService);

  train: TrainResult | undefined;
  from = '';
  to = '';
  date = '';
  rawDate = '';

  loading = false;
  error: string | null = null;

  selectedWagonIndex = 0;
  selectedSeat: number | null = null;

  readonly wagonTypeLabels = WAGON_TYPE_LABELS;

  get selectedWagon(): WagonInfo | undefined {
    return this.train?.wagons[this.selectedWagonIndex];
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const trainId = params['trainId'];
      this.from = params['from'] ?? '';
      this.to = params['to'] ?? '';
      this.rawDate = params['date'] ?? '';
      this.date = this.rawDate ? this.formatDate(this.rawDate) : '';
      this.selectedWagonIndex = 0;
      this.selectedSeat = null;

      if (trainId && this.rawDate) {
        this.loading = true;
        this.error = null;
        this.trainApi.getWagons(trainId, this.rawDate).subscribe({
          next: wagons => {
            this.train = {
              id: trainId,
              name: params['trainName'] ?? '',
              type: params['trainType'] ?? '',
              from: this.from,
              to: this.to,
              departure: params['departureAt'] ?? '',
              arrival: params['arrivalAt'] ?? '',
              duration: '',
              availableSeats: 0,
              route: params['route'] ?? '',
              wagons,
            };
            this.loading = false;
          },
          error: () => {
            this.error = 'Не вдалося завантажити вагони. Спробуйте ще раз.';
            this.loading = false;
          },
        });
      }
    });
  }

  private formatDate(iso: string): string {
    const d = new Date(iso);
    if (isNaN(d.getTime())) return iso;
    return d.toLocaleDateString('uk-UA', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }

  selectWagon(index: number): void {
    this.selectedWagonIndex = index;
    this.selectedSeat = null;
  }

  onSeatSelected(seatNumber: number): void {
    this.selectedSeat = this.selectedSeat === seatNumber ? null : seatNumber;
  }

  proceedToPassenger(): void {
    if (!this.selectedSeat || !this.train) return;
    this.router.navigate(['/passenger'], {
      queryParams: {
        trainId: this.train.id,
        from: this.from,
        to: this.to,
        date: this.date,
        rawDate: this.rawDate,
        wagon: this.selectedWagon?.number,
        wagonId: this.selectedWagon?.id,
        seat: this.selectedSeat,
        price: this.selectedWagon!.price,
        route: this.train.route,
        trainName: this.train.name,
        departureAt: this.train.departure,
        arrivalAt: this.train.arrival,
      },
    });
  }

  goBack(): void {
    this.router.navigate(['/search-results']);
  }
}
