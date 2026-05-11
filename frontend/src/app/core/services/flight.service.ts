import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Flight } from '../../shared/models/models';

@Injectable({
  providedIn: 'root'
})
export class FlightService {
  private apiUrl = 'http://localhost:5085/api/Flights';

  constructor(private http: HttpClient) { }

  getFlights(origin?: string, destination?: string): Observable<Flight[]> {
    let params = new HttpParams();
    if (origin) params = params.set('origin', origin);
    if (destination) params = params.set('destination', destination);
    
    return this.http.get<Flight[]>(this.apiUrl, { params });
  }

  getFlight(id: number): Observable<Flight> {
    return this.http.get<Flight>(`${this.apiUrl}/${id}`);
  }

  createFlight(flight: any): Observable<Flight> {
    return this.http.post<Flight>(this.apiUrl, flight);
  }

  deleteFlight(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  getSeats(flightId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${flightId}/seats`);
  }

  getAirlines(): Observable<any[]> {
    return this.http.get<any[]>('http://localhost:5085/api/Airlines');
  }

  getRoutes(): Observable<any[]> {
    return this.http.get<any[]>('http://localhost:5085/api/Routes');
  }
}
