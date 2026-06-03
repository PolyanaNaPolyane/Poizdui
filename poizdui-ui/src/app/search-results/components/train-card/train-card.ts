import { Component, EventEmitter, Input, Output } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TrainResult } from '../../../shared/models/train.model';

@Component({
  selector: 'app-train-card',
  templateUrl: './train-card.html',
  styleUrl: './train-card.scss',
  imports: [DatePipe],
})
export class TrainCardComponent {
  @Input() train!: TrainResult;
  @Output() seatSelected = new EventEmitter<TrainResult>();

  formatDuration(span: string): string {
    const [h, m] = span.split(':');
    return `${parseInt(h, 10)} год ${m} хв`;
  }
}
