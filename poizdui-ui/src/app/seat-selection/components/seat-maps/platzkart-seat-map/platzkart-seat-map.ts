import { Component, EventEmitter, Input, Output } from '@angular/core';
import { SeatInfo } from '../../../../shared/models/wagon.model';

interface Compartment {
  index: number;
  upper: [number, number];
  lower: [number, number];
  sideUpper: number;
  sideLower: number;
}

@Component({
  selector: 'app-platzkart-seat-map',
  templateUrl: './platzkart-seat-map.html',
  styleUrl: './platzkart-seat-map.scss',
  imports: [],
})
export class PlatzkartSeatMapComponent {
  @Input() seats: SeatInfo[] = [];
  @Input() selectedSeat: number | null = null;
  @Output() seatSelected = new EventEmitter<number>();

  get compartmentCount(): number {
    return Math.round(this.seats.length / 6);
  }

  get compartments(): Compartment[] {
    const count = this.compartmentCount;
    return Array.from({ length: count }, (_, i) => ({
      index: i + 1,
      upper: [4 * i + 2, 4 * i + 4] as [number, number],
      lower: [4 * i + 1, 4 * i + 3] as [number, number],
      sideUpper: 4 * count + 2 * i + 2,
      sideLower: 4 * count + 2 * i + 1,
    }));
  }

  get compartmentsReversed(): Compartment[] {
    return [...this.compartments].reverse();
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
