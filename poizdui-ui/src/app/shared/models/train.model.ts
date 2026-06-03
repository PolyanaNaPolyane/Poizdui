import { WagonInfo } from './wagon.model';

export interface TrainResult {
  id: string;
  name: string;
  type: string;
  departure: string;
  arrival: string;
  duration: string;
  availableSeats: number;
  minPrice?: number;
  maxPrice?: number;
  route: string;
  from: string;
  to: string;
  wagons: WagonInfo[];
}
