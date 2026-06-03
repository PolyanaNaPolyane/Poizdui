export interface ReviewDto {
  id: string;
  userName: string;
  rating: number;
  comment: string;
  createdAt: string;
  trainCarNumber: number;
}

export interface CreateReviewRequest {
  trainCarId: string;
  rating: number;
  comment: string;
}
