import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-search-summary',
  templateUrl: './search-summary.html',
  styleUrl: './search-summary.scss',
  imports: [],
})
export class SearchSummaryComponent {
  @Input() from = '';
  @Input() to = '';
  @Input() date = '';
  @Output() changeRequested = new EventEmitter<void>();
}
