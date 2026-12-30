# Stayora — Accommodation & Reservation Platform

<p align="center">
  <strong>A modern accommodation discovery and reservation management platform built with ASP.NET Core MVC and MongoDB.</strong>
</p>

<p align="center">
  <img src="MYAcademy_AirbnbProject/wwwroot/Images/Homepage1.png" alt="Stayora homepage" width="900">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white">
  <img src="https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white">
  <img src="https://img.shields.io/badge/Database-MongoDB-47A248?logo=mongodb&logoColor=white">
  <img src="https://img.shields.io/badge/Languages-TR%20%7C%20EN%20%7C%20DE-0A7EA4">
</p>

## Overview

**Stayora** is an accommodation discovery and reservation platform developed with **ASP.NET Core MVC (.NET 10)** and **MongoDB**. It combines a visitor-facing experience for discovering stays and submitting reservation requests with an administration panel for managing accommodation listings, customers, reservations, locations and guest reviews.

The application uses a service-oriented structure: controllers handle HTTP requests, DTOs define data contracts, services encapsulate application operations, AutoMapper supports object mapping, and MongoDB stores application data.

Stayora supports **Turkish, English and German** and includes AI-assisted translation and guest review analysis features.

## Features

### Visitor experience
- Responsive homepage with featured accommodation listings.
- Accommodation discovery and listing pages.
- Stay detail pages with photos, descriptions, location, capacity, amenities and guest reviews.
- Search and filtering options for discovering accommodation.
- Reservation request form with guest and stay details.
- Reservation success page.
- Turkish, English and German interface localization.

### Administration panel
- Administrator sign-in with cookie-based authentication.
- Dashboard with reservation, customer, accommodation, revenue, occupancy and review metrics.
- Accommodation management: create, list and update stays.
- Category and amenity management.
- City and district management.
- Customer management.
- Reservation management and status updates.
- Reservation calendar with daily activity, arrivals, departures and occupancy information.
- Cancellation request management.
- Guest review moderation, including approval, hiding, editing and deletion workflows.

### AI and localization
- Resource-based localization using `.resx` files.
- AI-assisted accommodation title and description translation.
- AI-supported guest review analysis and insight presentation.

> AI functionality requires the provider configuration and a valid API credential. Never commit API keys or other secrets to source control.

## Screenshots

All screenshots are stored in `MYAcademy_AirbnbProject/wwwroot/Images/`. GitHub renders these repository-relative image links automatically.

### Homepage and visitor experience

| Turkish homepage | English homepage |
|---|---|
| ![Turkish homepage](MYAcademy_AirbnbProject/wwwroot/Images/Homepage1.png) | ![English homepage](MYAcademy_AirbnbProject/wwwroot/Images/Homepage2.png) |

![German homepage](MYAcademy_AirbnbProject/wwwroot/Images/Homepage3.png)

### Accommodation discovery and details

![Stay listing and filters](MYAcademy_AirbnbProject/wwwroot/Images/Stays.png)

![Accommodation detail](MYAcademy_AirbnbProject/wwwroot/Images/HouseDetail.png)

![Accommodation detail — additional view](MYAcademy_AirbnbProject/wwwroot/Images/HouseDetail2.png)

![Accommodation management](MYAcademy_AirbnbProject/wwwroot/Images/Houses.png)

![Accommodation management — additional view](MYAcademy_AirbnbProject/wwwroot/Images/Houses2.png)

### Booking and reservation management

![Visitor reservation form](MYAcademy_AirbnbProject/wwwroot/Images/Booking.png)

![Reservation management](MYAcademy_AirbnbProject/wwwroot/Images/Reservation.png)

![Reservation calendar](MYAcademy_AirbnbProject/wwwroot/Images/Calender.png)

### Administration and regional management

![Administration dashboard](MYAcademy_AirbnbProject/wwwroot/Images/Dashboard.png)

![Regional management and map](MYAcademy_AirbnbProject/wwwroot/Images/Regions.png)

### Reviews and AI-assisted analysis

![Review management](MYAcademy_AirbnbProject/wwwroot/Images/Commits1.png)

![Review management — additional view](MYAcademy_AirbnbProject/wwwroot/Images/Commits2.png)

![AI review analysis](MYAcademy_AirbnbProject/wwwroot/Images/CommitsAI.png)

## Technology stack

| Technology | Purpose |
|---|---|
| C# | Main application language |
| .NET 10 | Application runtime and target framework |
| ASP.NET Core MVC | Web application architecture |
| MongoDB | NoSQL database |
| MongoDB.Driver / MongoDB.Bson | MongoDB access and BSON support |
| AutoMapper | Entity and DTO mapping |
| Bootstrap | Responsive UI components |
| JavaScript | Client-side interactions and calendar functionality |
| jQuery Validation | Client-side form validation |
| ASP.NET Core Localization | Turkish, English and German localization |
| Cookie Authentication | Administrator authentication |
| Gemini AI | AI-assisted translation and review insights |

## Architecture

The project separates request handling, data contracts, domain entities and application services.

```text
MYAcademy_AirbnbProject/
├── Controllers/
├── Dtos/
│   ├── AdminDtos/
│   ├── AmenityDtos/
│   ├── AppUserDtos/
│   ├── CalendarDtos/
│   ├── CategoryDtos/
│   ├── CityDtos/
│   ├── DashboardDtos/
│   ├── DistrictDtos/
│   ├── ExploreDtos/
│   ├── HouseDtos/
│   ├── ReservationDtos/
│   ├── ReviewDtos/
│   └── TranslationDtos/
├── Entities/
├── Mapping/
├── Models/
├── Resources/
├── Services/
│   ├── Abstract/
│   └── Concrete/
├── Settings/
├── ViewComponents/
├── Views/
└── wwwroot/
    ├── css/
    ├── Images/
    ├── js/
    └── lib/
```

### Layer responsibilities

- **Controllers:** Handle HTTP requests, coordinate operations and return views or responses.
- **Entities:** Represent MongoDB documents such as houses, users, reservations and reviews.
- **DTOs:** Define data structures for create, update, detail and list operations.
- **Services:** Encapsulate application and data-access operations behind interfaces.
- **Mapping:** Holds AutoMapper configuration.
- **Settings:** Contains strongly typed application configuration, including MongoDB settings.
- **ViewComponents:** Provides reusable layout and page components.
- **Resources:** Stores localized strings for supported cultures.
- **Views:** Contains Razor pages for visitor and administration interfaces.

## Database

The configured MongoDB database is:

```text
MYAcademyAirbnbDb
```

| Collection | Description |
|---|---|
| `Admins` | Administrator accounts |
| `AppUsers` | Guest and customer records |
| `Houses` | Accommodation listings |
| `Reservations` | Reservation records |
| `Reviews` | Guest reviews and ratings |
| `Categories` | Accommodation categories |
| `Amenities` | Accommodation facilities |
| `Cities` | City records |
| `Districts` | District and location records |

MongoDB connection details and collection names are configured through the `MongoDbSettings` section and a typed settings class.

## Localization

Supported cultures:

- Turkish — `tr-TR`
- English — `en-US`
- German — `de-DE`

Resource files:

```text
Resources/
├── SharedResource.resx
├── SharedResource.en-US.resx
└── SharedResource.de-DE.resx
```

The default request culture is Turkish (`tr-TR`). The selected culture can be preserved using a culture cookie.

## Authentication and security

The administration area uses cookie-based authentication.

- Dedicated administrator login and access-denied routes.
- HTTP-only authentication cookie.
- Secure cookie policy.
- Two-hour cookie expiration.
- Sliding expiration.

Before publishing or deploying:
- Keep MongoDB credentials and AI provider keys out of committed configuration files.
- Use .NET User Secrets for local development.
- Use environment variables or a managed secret store in production.
- Do not publish real customer information or production database exports.
- Review HTTPS and cookie settings for the target hosting environment.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [MongoDB Community Server](https://www.mongodb.com/try/download/community) or MongoDB Atlas
- [Visual Studio](https://visualstudio.microsoft.com/) with the ASP.NET and web development workload, or another compatible .NET IDE
- Git

### 1. Clone the repository

```bash
git clone <YOUR_GITHUB_REPOSITORY_URL>
cd <YOUR_REPOSITORY_FOLDER>
```

Replace the placeholders with your repository URL and folder name.

### 2. Configure MongoDB

The application reads its database configuration from `MongoDbSettings`. A local development configuration can use this structure:

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "MYAcademyAirbnbDb",
    "CategoryCollectionName": "Categories",
    "CityCollectionName": "Cities",
    "HouseCollectionName": "Houses",
    "AppUserCollectionName": "AppUsers",
    "ReservationCollectionName": "Reservations",
    "ReviewCollectionName": "Reviews",
    "DistrictCollectionName": "Districts",
    "AmenityCollectionName": "Amenities",
    "AdminCollectionName": "Admins"
  }
}
```

For MongoDB Atlas or another hosted instance, provide your own connection string. Do not commit credentials.

### 3. Configure local secrets

From the project directory:

```bash
dotnet user-secrets init
dotnet user-secrets set "MongoDbSettings:ConnectionString" "YOUR_MONGODB_CONNECTION_STRING"
```

If an AI service requires an API key, configure it using the configuration key expected by that service implementation. Do not put the key in a committed `appsettings.json`.

### 4. Restore packages

```bash
dotnet restore
```

### 5. Run the application

From the solution directory:

```bash
dotnet run --project MYAcademy_AirbnbProject/MYAcademy_AirbnbProject.csproj
```

Open the local URL printed in the terminal. The address and port depend on the active launch profile.

## NuGet packages

| Package | Version |
|---|---:|
| AutoMapper | 13.0.1 |
| MongoDB.Bson | 3.14.0 |
| MongoDB.Driver | 3.14.0 |
| MongoDB.Driver.Core | 2.30.0 |
| SharpCompress | 0.50.10 |
| Snappier | 1.3.2 |

Client-side libraries are also included under `wwwroot/lib`, including Bootstrap, jQuery and jQuery Validation.

## Main application areas

| Area | Controller |
|---|---|
| Visitor homepage | `HomeController` |
| Accommodation discovery | `ExploreController` |
| Booking flow | `BookingController` |
| Reservation administration | `ReservationController` |
| Reservation calendar | `CalendarController` |
| Accommodation management | `HouseController` |
| Customer management | `AppUserController` |
| Review management | `ReviewController` |
| Category management | `CategoryController` |
| Amenity management | `AmenityController` |
| City management | `CityController` |
| District management | `DistrictController` |
| Language selection | `LanguageController` |
| Translation operations | `TranslationController` |
| Admin dashboard and layout | `AdminLayoutController` |

## Potential future improvements

- Automated unit and integration tests.
- More granular authorization policies and administrator roles.
- Email notifications for reservation lifecycle events.
- Payment provider integration.
- CI/CD pipeline and deployment automation.
- Structured logging, monitoring and centralized error reporting.

## Contributing

1. Fork the repository.
2. Create a feature branch.
3. Commit your changes with a clear message.
4. Push the branch to your fork.
5. Open a pull request describing the change.

## License

No license has been specified yet. Unless a license is added to the repository, all rights are reserved by the repository owner.

---

<p align="center">
  <strong>Stayora</strong><br>
  Discover places. Create experiences.
</p>
