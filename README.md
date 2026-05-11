# ✈️ Traavellio - Modern Flight Booking System

Welcome to **Traavellio**, a robust and dynamic full-stack flight booking application built with an N-Tier Clean Architecture backend and a feature-driven Angular frontend.

![Traavellio Admin Panel UI](https://via.placeholder.com/1000x500.png?text=Traavellio+Flight+Booking+System)

## 🌟 Key Features

### For Travelers
*   **Search & Discovery:** Instantly search for flights across multiple cities based on departure/arrival locations.
*   **Seamless Booking Pipeline:** Dynamic passenger details capture, automated seat assignment, and responsive flow.
*   **Seat Class Selection:** Dynamic pricing adjustments based on selected classes (Economy, First Class, etc.).
*   **My Bookings:** Personalized dashboard to track active and historical flight itineraries.
*   **Secure Authentication:** JWT-based user login and registration system.

### For Administrators
*   **Admin Control Center:** A dedicated, protected dashboard for platform oversight.
*   **Flight Management:** Easily schedule, publish, and manage domestic/international flights.
*   **Booking Oversight:** Track real-time bookings across the entire platform.
*   **Platform Analytics:** View total revenue, total users, active flights, and live booking counts.

---

## 🛠️ Technology Stack

**Frontend Architecture (Angular 21)**
*   **Framework:** Angular with standalone components.
*   **Architecture:** Domain-Driven Feature Modules (`core/`, `shared/`, `features/`).
*   **Styling:** Custom CSS with modern UI principles (Glassmorphism, vibrant palettes, hover animations).
*   **Routing:** Protected routes utilizing Angular Route Guards for standard users vs. admins.

**Backend Architecture (ASP.NET Core)**
*   **Framework:** .NET 10 (ASP.NET Core Web API).
*   **Architecture:** Clean Architecture (Core Domain, Application Services, Infrastructure Repositories, API).
*   **Database:** Microsoft SQL Server with Entity Framework Core (Code-First approach).
*   **Security:** JWT Bearer Authentication and Role-Based Authorization policies.

---

## 📁 Project Structure

```text
FlightBookingSystem/
├── backend/
│   ├── API/            # Controllers, Middleware, API Extensions
│   ├── Application/    # Business Logic Services, DTOs
│   ├── Core/           # Domain Models, Custom Exceptions, Interfaces
│   └── Infrastructure/ # EF Core Data Context, Migrations, Repositories
└── frontend/
    └── src/app/
        ├── core/       # Singleton Services (Auth, Booking, Flight) & Guards
        ├── shared/     # Shared Interfaces and Models
        └── features/   # Feature slices (Admin, Auth, Booking, Public)
```

---

## 🚀 Getting Started

### Prerequisites
*   [Node.js](https://nodejs.org/) and Angular CLI
*   [.NET 10 SDK](https://dotnet.microsoft.com/)
*   SQL Server LocalDB (or any SQL Server instance)

### 1. Database Setup & Backend Initialization
Navigate to the backend directory and run the application. The system uses Entity Framework Core to automatically build the database schema and seed initial mock data (Airports, Routes, Seat Classes) on startup.
```bash
cd backend
dotnet run
```
*The backend API will typically start on `http://localhost:5000` or the port specified in your `launchSettings.json`.*

### 2. Frontend Initialization
Open a separate terminal window, navigate to the frontend directory, install the required NPM packages, and start the development server.
```bash
cd frontend
npm install
npm start
```
*The Angular app will compile and become available at `http://localhost:4200` (or `57961` if overridden).*

### 3. Testing the Application
1.  Navigate to the frontend URL in your browser.
2.  Click **Get Started** to register an account. 
3.  *Note: The system logic automatically grants `Admin` privileges to the very first user who registers on a fresh database.*

---

## 🤝 Contributing
Contributions, issues, and feature requests are welcome! 

## 📝 License
This project is open-source and available under the [MIT License](LICENSE).
