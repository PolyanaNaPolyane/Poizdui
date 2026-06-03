import { Component, ElementRef, Input, OnChanges, ViewChild, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TrainApiService } from '../../../shared/services/train-api.service';
import { AuthService } from '../../../auth/auth.service';
import { ReviewDto } from '../../../shared/models/review.model';
import { WagonInfo } from '../../../shared/models/wagon.model';

@Component({
  selector: 'app-train-reviews',
  templateUrl: './train-reviews.html',
  styleUrl: './train-reviews.scss',
  imports: [DatePipe, FormsModule],
})
export class TrainReviewsComponent implements OnChanges {
  @Input() trainId = '';
  @Input() wagons: WagonInfo[] = [];

  private trainApi = inject(TrainApiService);
  private auth = inject(AuthService);

  reviews: ReviewDto[] = [];
  loading = false;
  error = false;

  formRating = 0;
  formWagonId = '';
  formComment = '';
  submitting = false;
  submitError = '';

  readonly formStars = [1, 2, 3, 4, 5];

  @ViewChild('reviewsList') reviewsList!: ElementRef<HTMLDivElement>;

  get isLoggedIn(): boolean {
    return this.auth.isLoggedIn;
  }

  ngOnChanges(): void {
    if (this.wagons.length && !this.formWagonId) {
      this.formWagonId = this.wagons[0].id;
    }
    if (!this.trainId) return;
    this.loading = true;
    this.error = false;
    this.trainApi.getReviews(this.trainId).subscribe({
      next: data => {
        this.reviews = data;
        this.loading = false;
      },
      error: () => {
        this.error = true;
        this.loading = false;
      },
    });
  }

  scrollReviews(direction: -1 | 1): void {
    this.reviewsList.nativeElement.scrollBy({ left: direction * 300, behavior: 'smooth' });
  }

  setRating(rating: number): void {
    this.formRating = rating;
  }

  submitReview(): void {
    if (!this.formRating || !this.formWagonId || !this.formComment.trim()) return;
    this.submitting = true;
    this.submitError = '';
    this.trainApi.createReview(
      this.trainId,
      { trainCarId: this.formWagonId, rating: this.formRating, comment: this.formComment.trim() }
    ).subscribe({
      next: newReview => {
        const claims = this.auth.identityClaims;
        const name = `${claims['given_name'] ?? ''} ${claims['family_name'] ?? ''}`.trim()
          || (claims['name'] as string)
          || 'Ви';
        this.reviews = [{ ...newReview, userName: name }, ...this.reviews];
        this.formRating = 0;
        this.formComment = '';
        this.submitting = false;
      },
      error: () => {
        this.submitError = 'Не вдалося відправити відгук. Спробуйте ще раз.';
        this.submitting = false;
      },
    });
  }

  get overallRating(): number {
    if (!this.reviews.length) return 0;
    const sum = this.reviews.reduce((acc, r) => acc + r.rating, 0);
    return Math.round((sum / this.reviews.length) * 2) / 2;
  }

  stars(rating: number): ('full' | 'half' | 'empty')[] {
    return Array.from({ length: 5 }, (_, i) => {
      if (i + 1 <= rating) return 'full';
      if (i < rating) return 'half';
      return 'empty';
    });
  }
}
