import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ModeratorService {
  private http = inject(HttpClient);

  getTrains(): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/trains/all-for-moderator`); 
  }

  createTrain(train: { code: string; type: string }): Observable<any> {
    return this.http.post<any>(`${environment.apiBaseUrl}/api/trains`, train);
  }

  updateTrain(id: string, train: { code: string; type: string }): Observable<any> {
    return this.http.put<any>(`${environment.apiBaseUrl}/api/trains/${id}`, train);
  }

  createCarriage(trainId: string, carriage: { number: number; type: string; totalSeats: number }): Observable<any> {
    return this.http.post<any>(`${environment.apiBaseUrl}/api/trains/${trainId}/carriages`, carriage);
  }

  deleteTrain(trainId: string): Observable<any> {
    return this.http.delete<any>(`${environment.apiBaseUrl}/api/trains/${trainId}`);
  }

  getCarriagesCount(trainId: string): Observable<number> {
    return this.http.get<number>(`${environment.apiBaseUrl}/api/trains/${trainId}/carriages/count`);
  }

  deleteCarriage(carriageId: string): Observable<void> {
    return this.http.delete<void>(`${environment.apiBaseUrl}/api/trains/carriages/${carriageId}`);
  }

  updateCarriage(carriageId: string, carriage: { type: string; totalSeats: number }): Observable<any> {
    return this.http.put<any>(`${environment.apiBaseUrl}/api/trains/carriages/${carriageId}`, carriage);
  }

  getRoutes(): Observable<any[]> {
    return this.http.get<any[]>('${environment.apiBaseUrl}/api/moderator/routes');
  }

  createRoute(route: { originStationId: string; destinationStationId: string; basePrice: number }): Observable<any> {
    return this.http.post<any>('${environment.apiBaseUrl}/api/moderator/routes', route);
  }

  updateRoute(id: string, route: { originStationId: string; destinationStationId: string; basePrice: number }): Observable<any> {
    return this.http.put<any>(`${environment.apiBaseUrl}/api/moderator/routes/${id}`, route);
  }

  deleteRoute(id: string): Observable<any> {
    return this.http.delete<any>(`${environment.apiBaseUrl}/api/moderator/routes/${id}`);
  }

  getStations(): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/stations`); 
  }

  getReviewsForModeration(filters: { sortBy: string; routeFilter: string; ratingFilter: number | null }): Observable<any[]> {
    let params = new HttpParams()
      .set('sortBy', filters.sortBy)
      .set('routeFilter', filters.routeFilter);
    
    if (filters.ratingFilter !== null) {
      params = params.set('ratingFilter', filters.ratingFilter.toString());
    }

    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/reviews/moderation`, { params });
  }

  deleteReview(id: string): Observable<any> {
    return this.http.delete<any>(`${environment.apiBaseUrl}/api/reviews/${id}`);
  }

  getTopPositiveTrains(): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/reviews/analytics/top-positive`);
  }

  getTopNegativeTrains(): Observable<any[]> {
    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/reviews/analytics/top-negative`);
  }
}