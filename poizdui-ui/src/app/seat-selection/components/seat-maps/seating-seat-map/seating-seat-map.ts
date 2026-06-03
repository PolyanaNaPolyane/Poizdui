import { Component, EventEmitter, Input, Output } from '@angular/core';
import { SeatInfo } from '../../../../shared/models/wagon.model';

interface SeatRow {
  rowNum: number;
  leftA: number;
  leftB: number;
  rightC: number;
  rightD: number;
}

@Component({
  selector: 'app-seating-seat-map',
  templateUrl: './seating-seat-map.html',
  styleUrl: './seating-seat-map.scss',
  imports: [],
})
export class SeatingSeatMapComponent {
  @Input() seats: SeatInfo[] = [];
  @Input() selectedSeat: number | null = null;
  @Output() seatSelected = new EventEmitter<number>();

  get rows(): SeatRow[] {
    const count = Math.ceil(this.seats.length / 4);
    return Array.from({ length: count }, (_, i) => ({
      rowNum: i + 1,
      leftA: 4 * i + 1,
      leftB: 4 * i + 2,
      rightC: 4 * i + 3,
      rightD: 4 * i + 4,
    }));
  }

  exists(n: number): boolean {
    return this.seats.some(s => s.number === n);
  }

  isOccupied(n: number): boolean {
    return this.seats.find(s => s.number === n)?.isOccupied ?? false;
  }

  get lastRow(): SeatRow | undefined {
    return this.rows.at(-1);
  }

  get firstRow(): SeatRow | undefined {
    return this.rows[0];
  }

  select(n: number): void {
    if (!this.isOccupied(n)) {
      this.seatSelected.emit(n);
    }
  }
}
