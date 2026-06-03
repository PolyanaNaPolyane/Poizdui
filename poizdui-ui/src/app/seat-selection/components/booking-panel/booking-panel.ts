import { Component, EventEmitter, Input, Output } from '@angular/core';
import { WagonType, WAGON_TYPE_LABELS } from '../../../shared/models/wagon.model';

@Component({
  selector: 'app-booking-panel',
  templateUrl: './booking-panel.html',
  styleUrl: './booking-panel.scss',
  imports: [],
})
export class BookingPanelComponent {
  @Input() selectedSeat: number | null = null;
  @Input() wagonNumber: number | null = null;
  @Input() wagonType: WagonType | null = null;
  @Input() routeNumber = '';
  @Input() date = '';
  @Input() price = 0;
  @Output() proceedClicked = new EventEmitter<void>();

  get wagonTypeLabel(): string {
    return this.wagonType ? WAGON_TYPE_LABELS[this.wagonType] : '';
  }

  get wagonLabel(): string {
    return this.wagonNumber !== null ? `Вагон ${this.wagonNumber}` : '—';
  }
}
