import { Component, EventEmitter, Input, Output } from '@angular/core';
import { SeatInfo } from '../../../../shared/models/wagon.model';

interface LuxCompartment {
  left: number;
  right: number;
}

@Component({
  selector: 'app-lux-seat-map',
  templateUrl: './lux-seat-map.html',
  styleUrl: './lux-seat-map.scss',
  imports: [],
})
export class LuxSeatMapComponent {
  @Input() seats: SeatInfo[] = [];
  @Input() selectedSeat: number | null = null;
  @Output() seatSelected = new EventEmitter<number>();

  get compartments(): LuxCompartment[] {
    const count = Math.ceil(this.seats.length / 2);
    return Array.from({ length: count }, (_, k) => ({
      left: 2 * k + 1,
      right: 2 * k + 2,
    }));
  }

  isOccupied(n: number): boolean {
    return this.seats.find(s => s.number === n)?.isOccupied ?? false;
  }

  select(n: number): void {
    if (!this.isOccupied(n)) {
      this.seatSelected.emit(n);
    }
  }
}
