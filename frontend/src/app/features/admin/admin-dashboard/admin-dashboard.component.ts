import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BookingService } from '../../../core/services/booking.service';
import { FlightService } from '../../../core/services/flight.service';
import { Flight, Booking } from '../../../shared/models/models';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.css'
})
export class AdminDashboardComponent implements OnInit {
  stats: any = {};
  allBookings: Booking[] = [];
  flights: Flight[] = [];
  airlines: any[] = [];
  routes: any[] = [];
  showAddForm = false;
  
  // Navigation
  activeTab: string = 'dashboard';

  // For viewing booking details
  selectedBooking: Booking | null = null;
  showBookingModal = false;
  
  // For adding flights
  newFlight: any = {
    flightNumber: '',
    airlineId: null,
    routeId: null,
    departureTime: '',
    arrivalTime: '',
    basePrice: 0,
    totalSeats: 100
  };

  constructor(
    private bookingService: BookingService,
    private flightService: FlightService
  ) {}

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.bookingService.getAdminStats().subscribe(s => this.stats = s);
    this.bookingService.getAllBookings().subscribe(b => this.allBookings = b);
    this.flightService.getFlights('', '').subscribe(f => this.flights = f);
    this.flightService.getAirlines().subscribe(a => this.airlines = a);
    this.flightService.getRoutes().subscribe(r => this.routes = r);
  }

  addFlight() {
    if (!this.newFlight.flightNumber || !this.newFlight.airlineId || !this.newFlight.routeId || !this.newFlight.departureTime || !this.newFlight.arrivalTime) {
      alert('Please fill in all required fields (Flight Number, Airline, Route, Departure and Arrival Times).');
      return;
    }
    
    this.flightService.createFlight(this.newFlight).subscribe({
      next: () => {
        alert('Flight added successfully!');
        this.loadData();
        this.resetForm();
        this.showAddForm = false;
      },
      error: (err) => {
        console.error('Error adding flight', err);
        let msg = 'Error adding flight: ';
        if (err.error && typeof err.error === 'object' && err.error.errors) {
          // Handle ASP.NET Core Validation errors
          msg += Object.values(err.error.errors).flat().join(', ');
        } else {
          msg += err.error || err.message;
        }
        alert(msg);
      }
    });
  }

  deleteFlight(id: number) {
    if (confirm('Are you sure you want to delete this flight?')) {
      this.flightService.deleteFlight(id).subscribe(() => {
        this.loadData();
      });
    }
  }

  resetForm() {
    this.newFlight = {
      flightNumber: '',
      airlineId: null,
      routeId: null,
      departureTime: '',
      arrivalTime: '',
      basePrice: 0,
      totalSeats: 100
    };
  }

  viewBookingDetails(booking: Booking) {
    this.selectedBooking = booking;
    this.showBookingModal = true;
  }

  closeBookingModal() {
    this.showBookingModal = false;
    this.selectedBooking = null;
  }
}
