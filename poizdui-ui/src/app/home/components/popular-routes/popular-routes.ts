import { Component, EventEmitter, Input, Output } from '@angular/core';
import { PopularRoute } from '../../../shared/models/route.model';

@Component({
  selector: 'app-popular-routes',
  templateUrl: './popular-routes.html',
  styleUrl: './popular-routes.scss',
  imports: [],
})
export class PopularRoutesComponent {
  @Input() routes: PopularRoute[] = [];
  @Output() routeSelected = new EventEmitter<PopularRoute>();

  select(route: PopularRoute): void {
    this.routeSelected.emit(route);
  }
}
