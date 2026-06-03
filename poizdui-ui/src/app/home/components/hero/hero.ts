import { Component, EventEmitter, Output, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { SearchQuery } from '../../../shared/models/route.model';

@Component({
  selector: 'app-hero',
  templateUrl: './hero.html',
  styleUrl: './hero.scss',
  imports: [ReactiveFormsModule],
})
export class HeroComponent {
  @Output() searchRequested = new EventEmitter<SearchQuery>();

  private fb = inject(FormBuilder);
  readonly today = new Date().toISOString().slice(0, 10);

  form = this.fb.group({
    from: ['', [Validators.required]],
    to: ['', [Validators.required]],
    date: [this.today, Validators.required],
  });

  get fromCtrl() { return this.form.controls.from; }
  get toCtrl() { return this.form.controls.to; }

  submitted = false;

  search(): void {
    this.submitted = true;
    if (this.form.invalid) return;
    const { from, to, date } = this.form.value;
    this.searchRequested.emit({ from: from!, to: to!, date: date! });
  }
}
