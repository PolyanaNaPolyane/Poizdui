import { Component, Input } from '@angular/core';
import { Router } from '@angular/router';

export const BOOKING_STEPS = ['Потяг', 'Місце', 'Пасажир', 'Оплата'] as const;

const STEP_ROUTES: Record<number, string> = {
  0: '/search-results',
  1: '/seats',
  2: '/passenger',
};

@Component({
  selector: 'app-stepper',
  templateUrl: './stepper.html',
  styleUrl: './stepper.scss',
  imports: [],
})
export class StepperComponent {
  @Input() activeStep = 0;

  readonly steps = BOOKING_STEPS;

  constructor(private router: Router) {}

  navigateTo(index: number): void {
    if (index < this.activeStep && STEP_ROUTES[index]) {
      this.router.navigate([STEP_ROUTES[index]], { queryParamsHandling: 'preserve' });
    }
  }
}
