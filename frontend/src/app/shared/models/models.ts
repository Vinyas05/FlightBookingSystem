export interface User {
  id: number;
  username: string;
  fullName: string;
  email: string;
  role: string;
  phone: string;
  passportNumber: string;
  isActive: boolean;
}

export interface Airline {
  id: number;
  airlineName: string;
  airlineCode: string;
  logoUrl: string;
}

export interface Airport {
  id: number;
  airportName: string;
  airportCode: string;
  city: string;
  country: string;
}

export interface FlightRoute {
  id: number;
  originAirport?: Airport;
  destinationAirport?: Airport;
  distanceKm: number;
  estimatedDuration: string;
}

export interface Flight {
  id: number;
  flightNumber: string;
  airlineId: number;
  airline?: Airline;
  routeId: number;
  route?: FlightRoute;
  departureTime: string;
  arrivalTime: string;
  basePrice: number;
  totalSeats: number;
  availableSeats: number;
  status: string;
}

export interface BookingPassenger {
  id: number;
  fullName: string;
  age: number;
  gender: string;
  passportNumber?: string;
  seatId: number;
  mealPreference: string;
}

export interface Booking {
  id: number;
  userId: number;
  user?: User;
  flightId: number;
  flight?: Flight;
  pnrNumber: string;
  bookingDate: string;
  numberOfPassengers: number;
  totalAmount: number;
  status: string;
  paymentStatus: string;
  passengers?: BookingPassenger[];
}

export interface AuthResponse {
  token: string;
  username: string;
  role: string;
  userId: number;
}
