import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { StepperComponent } from '../shared/components/stepper/stepper';
import { SearchSummaryComponent } from './components/search-summary/search-summary';
import { TrainCardComponent } from './components/train-card/train-card';
import { TrainResult } from '../shared/models/train.model';
import { TrainApiService } from '../shared/services/train-api.service';

@Component({
  selector: 'app-search-results',
  templateUrl: './search-results.html',
  styleUrl: './search-results.scss',
  imports: [StepperComponent, SearchSummaryComponent, TrainCardComponent],
})
export class SearchResultsComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private trainApi = inject(TrainApiService);

  from = '';
  to = '';
  date = '';
  rawDate = '';

  trains: TrainResult[] = [];
  loading = false;
  error: string | null = null;

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.from = params['from'] ?? '';
      this.to = params['to'] ?? '';
      this.rawDate = params['date'] ?? '';
      this.date = this.rawDate ? this.formatDate(this.rawDate) : '';
      this.loadTrains();
    });
  }

  private loadTrains(): void {
    if (!this.from || !this.to || !this.rawDate) return;
    this.loading = true;
    this.error = null;
    this.trainApi.searchTrains(this.from, this.to, this.rawDate).subscribe({
      next: trains => {
        this.trains = trains;
        this.loading = false;
      },
      error: () => {
        this.error = 'Не вдалося завантажити поїзди. Спробуйте ще раз.';
        this.loading = false;
      },
    });
  }

  private formatDate(iso: string): string {
    const d = new Date(iso);
    if (isNaN(d.getTime())) return iso;
    return d.toLocaleDateString('uk-UA', { day: '2-digit', month: '2-digit', year: 'numeric' });
  }

  changeSearch(): void {
    this.router.navigate(['/']);
  }

  selectSeat(train: TrainResult): void {
    this.router.navigate(['/seats'], {
      queryParams: {
        trainId: train.id,
        trainName: train.name,
        trainType: train.type,
        departureAt: train.departure,
        arrivalAt: train.arrival,
        route: train.route,
        from: train.from,
        to: train.to,
        date: this.rawDate,
      },
    });
  }
}
