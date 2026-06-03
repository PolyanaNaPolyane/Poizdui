import { Component, Input } from '@angular/core';
import { FaqItem } from '../../../shared/models/route.model';

@Component({
  selector: 'app-faq',
  templateUrl: './faq.html',
  styleUrl: './faq.scss',
  imports: [],
})
export class FaqComponent {
  @Input() items: FaqItem[] = [];
  openIndex: number | null = null;

  toggle(index: number): void {
    this.openIndex = this.openIndex === index ? null : index;
  }
}
