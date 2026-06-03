export type WagonType = 'platzkart' | 'coupe' | 'lux' | 'seating';

export const WAGON_SEAT_COUNTS: Record<WagonType, number> = {
  platzkart: 54,
  coupe: 36,
  lux: 18,
  seating: 80,
};

export const WAGON_TYPE_LABELS: Record<WagonType, string> = {
  platzkart: 'Плацкарт',
  coupe: 'Купе',
  lux: 'Люкс',
  seating: 'Сидячий',
};

export interface SeatInfo {
  number: number;
  isOccupied: boolean;
}

export interface WagonInfo {
  id: string;
  number: number;
  type: WagonType;
  price: number;
  seats: SeatInfo[];
}
