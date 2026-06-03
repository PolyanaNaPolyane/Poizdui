import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TrainResult } from '../models/train.model';
import { WagonInfo } from '../models/wagon.model';
import { ReviewDto, CreateReviewRequest } from '../models/review.model';
import { PopularRoute } from '../models/route.model';
import { environment } from '../../../environments/environment';

export interface ReserveTicketRequest {
  firstName: string;
  lastName: string;
  email: string;
  trainId: string;
  trainCarId: string;
  seatNumber: number;
  departureAt: string;
  price: number;
}

export interface ReservedTicketDto {
  ticketId: string;
  payPalOrderId: string;
  approveUrl: string;
}

export interface BookedTicketDto {
  trainId: string;
  trainCarId: string;
  seatNumber: number;
  departureAt: string;
  qrPayload: string;
}

export interface UserTicketDto {
  id: string;
  from: string;
  to: string;
  departureAt: string;
  arrivalAt: string;
  trainName: string;
  wagonNumber: number;
  seatNumber: number;
  routeNumber: string;
  price: number;
  qrPayload: string;
}

@Injectable({ providedIn: 'root' })
export class TrainApiService {
  private http = inject(HttpClient);
  private base = environment.apiBaseUrl;

  searchTrains(from: string, to: string, date: string): Observable<TrainResult[]> {
    const params = new HttpParams()
      .set('from', from)
      .set('to', to)
      .set('date', date);
    return this.http.get<TrainResult[]>(`${this.base}/api/trains`, { params });
  }

  getPopularRoutes(): Observable<PopularRoute[]> {
    return this.http.get<PopularRoute[]>(`${this.base}/api/trains/popular-routes`);
  }

  getWagons(trainId: string, date: string): Observable<WagonInfo[]> {
    const params = new HttpParams().set('date', date);
    return this.http.get<WagonInfo[]>(`${this.base}/api/trains/${trainId}/wagons`, { params });
  }

  getReviews(trainId: string): Observable<ReviewDto[]> {
    return this.http.get<ReviewDto[]>(`${this.base}/api/trains/${trainId}/reviews`);
  }

  createReview(trainId: string, request: CreateReviewRequest): Observable<ReviewDto> {
    return this.http.post<ReviewDto>(
      `${this.base}/api/trains/${trainId}/reviews`,
      request,
    );
  }

  reserveTicket(request: ReserveTicketRequest): Observable<ReservedTicketDto> {
    return this.http.post<ReservedTicketDto>(`${this.base}/api/tickets/reserve`, request);
  }

  confirmTicket(ticketId: string, payPalOrderId: string): Observable<BookedTicketDto> {
    return this.http.post<BookedTicketDto>(
      `${this.base}/api/tickets/${ticketId}/confirm`,
      { payPalOrderId }
    );
  }

  cancelTicket(ticketId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/api/tickets/${ticketId}`);
  }

  getUserTickets(): Observable<UserTicketDto[]> {
    return this.http.get<UserTicketDto[]>(`${this.base}/api/tickets/my`, {
    });
  }

  getGoogleWalletUrl(ticketId: string): Observable<{ url: string }> {
    return this.http.post<{ url: string }>(
      `${this.base}/api/tickets/${ticketId}/google-wallet`,
      {},
    );
  }
}
