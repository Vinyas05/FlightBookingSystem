import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FlightService } from '../../core/services/flight.service';

@Component({
  selector: 'app-seat-map',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './seat-map.component.html',
  styleUrl: './seat-map.component.css'
})
export class SeatMapComponent implements OnInit {
  @Input() flightId!: number;
  @Input() passengerCount: number = 1;
  @Output() seatSelected = new EventEmitter<any[]>();
  @Output() closed = new EventEmitter<void>();

  seats: any[] = [];
  selectedSeats: any[] = [];
  loading = true;

  constructor(private flightService: FlightService) {}

  ngOnInit() {
    this.loadSeats();
  }

  loadSeats() {
    this.loading = true;
    this.flightService.getSeats(this.flightId).subscribe({
      next: (data) => {
        this.seats = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading seats', err);
        this.loading = false;
      }
    });
  }

  selectSeat(seat: any) {
    if (!seat.isAvailable) return;

    const index = this.selectedSeats.findIndex(s => s.id === seat.id);
    if (index > -1) {
      // Unselect if already selected
      this.selectedSeats.splice(index, 1);
    } else {
      // Select if we haven't reached passenger count
      if (this.selectedSeats.length < this.passengerCount) {
        this.selectedSeats.push(seat);
      } else if (this.passengerCount === 1) {
        // For single passenger, just swap selection
        this.selectedSeats = [seat];
      }
    }
  }

  isSelected(seat: any): boolean {
    return this.selectedSeats.some(s => s.id === seat.id);
  }

  confirmSelection() {
    if (this.selectedSeats.length === this.passengerCount) {
      this.seatSelected.emit(this.selectedSeats);
    }
  }

  get totalAmount(): number {
    return this.selectedSeats.reduce((sum, seat) => sum + (seat.seatClass?.priceMultiplier || 1), 0);
  }
}
