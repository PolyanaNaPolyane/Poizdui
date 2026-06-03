import { Component, EventEmitter, Input, Output } from '@angular/core';
import { SeatInfo } from '../../../../shared/models/wagon.model';

interface Compartment {
  lowerLeft: number;
  upperLeft: number;
  lowerRight: number;
  upperRight: number;
}

@Component({
  selector: 'app-coupe-seat-map',
  templateUrl: './coupe-seat-map.html',
  styleUrl: './coupe-seat-map.scss',
  imports: [],
})
export class CoupeSeatMapComponent {
  @Input() seats: SeatInfo[] = [];
  @Input() selectedSeat: number | null = null;
  @Output() seatSelected = new EventEmitter<number>();

  get compartments(): Compartment[] {
    const count = Math.ceil(this.seats.length / 4);
    return Array.from({ length: count }, (_, k) => ({
      lowerLeft:  4 * k + 1,
      upperLeft:  4 * k + 2,
      lowerRight: 4 * k + 3,
      upperRight: 4 * k + 4,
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
