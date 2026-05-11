import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { FlightService } from '../../../core/services/flight.service';
import { BookingService } from '../../../core/services/booking.service';
import { AuthService } from '../../../core/services/auth.service';
import { Router } from '@angular/router';
import { Flight, Airport } from '../../../shared/models/models';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  origin: string = '';
  destination: string = '';
  flights: Flight[] = [];
  airports: Airport[] = [];
  searched: boolean = false;
  
  showClassSelection: boolean = false;
  showPassengerCount: boolean = false;
  passengerCount: number = 1;
  selectedFlight: Flight | null = null;
  seatClasses: any[] = [];
  selectedClass: any = null;
  booking: boolean = false;

  constructor(
    private flightService: FlightService,
    private bookingService: BookingService,
    private authService: AuthService,
    private router: Router,
    private http: HttpClient
  ) {}

  ngOnInit() {
    this.loadAirports();
    this.loadSeatClasses();
  }

  loadAirports() {
    this.http.get<Airport[]>('http://localhost:5085/api/Airports').subscribe(data => {
      this.airports = data;
    });
  }

  loadSeatClasses() {
    this.http.get<any[]>('http://localhost:5085/api/SeatClasses').subscribe(data => {
      this.seatClasses = data;
    });
  }

  searchFlights(event: Event) {
    event.preventDefault();
    this.flightService.getFlights(this.origin, this.destination).subscribe({
      next: (data) => {
        this.flights = data;
        this.searched = true;
      },
      error: (err) => console.error('Error searching flights', err)
    });
  }

  bookFlight(flight: Flight) {
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }
    this.selectedFlight = flight;
    this.showPassengerCount = true;
  }

  continueToClass() {
    this.showPassengerCount = false;
    this.showClassSelection = true;
  }

  showPassengerDetails: boolean = false;
  passengers: any[] = [];
  availableSeatsOfClass: any[] = [];

  continueToPassengerDetails() {
    if (!this.selectedFlight || !this.selectedClass) return;
    
    this.booking = true;
    const user = this.authService.getUser();
    
    this.flightService.getSeats(this.selectedFlight.id).subscribe({
      next: (seats) => {
        this.booking = false;
        this.availableSeatsOfClass = seats.filter(s => s.seatClassId === this.selectedClass.id && s.isAvailable);
        
        if (this.availableSeatsOfClass.length < this.passengerCount) {
          alert(`Sorry, only ${this.availableSeatsOfClass.length} seats available in ${this.selectedClass.className}`);
          return;
        }

        this.passengers = [];
        for (let i = 0; i < this.passengerCount; i++) {
          this.passengers.push({
            fullName: i === 0 ? user.username : '',
            age: null,
            gender: 'M',
            passportNumber: '',
            seatId: this.availableSeatsOfClass[i].id,
            mealPreference: 'None'
          });
        }
        
        this.showClassSelection = false;
        this.showPassengerDetails = true;
      },
      error: (err) => {
        this.booking = false;
        alert('Error checking seat availability');
      }
    });
  }

  isPassengerDetailsValid(): boolean {
    if (!this.passengers || this.passengers.length === 0) return false;
    for (let p of this.passengers) {
      if (!p.fullName || p.fullName.trim() === '') return false;
      if (!p.age || p.age <= 0 || p.age > 120) return false;
    }
    return true;
  }

  confirmBooking() {
    if (!this.selectedFlight || !this.isPassengerDetailsValid() || this.booking) return;

    this.booking = true;

    // Provide default for empty passport numbers
    const finalizedPassengers = this.passengers.map(p => ({
      ...p,
      passportNumber: p.passportNumber && p.passportNumber.trim() !== '' ? p.passportNumber : 'N/A'
    }));

    const bookingRequest = {
      flightId: this.selectedFlight!.id,
      passengers: finalizedPassengers
    };

    this.bookingService.createBooking(bookingRequest).subscribe({
      next: (res) => {
        this.booking = false;
        this.showPassengerDetails = false;
        alert('Payment Successful! Your booking is confirmed.');
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.booking = false;
        alert(err.error || 'Failed to book flight');
      }
    });
  }

  get totalPrice(): number {
    if (!this.selectedFlight || !this.selectedClass) return 0;
    return this.selectedFlight.basePrice * this.selectedClass.priceMultiplier * this.passengerCount;
  }
}
