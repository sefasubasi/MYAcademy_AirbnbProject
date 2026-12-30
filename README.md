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

The administration panel is organized around the dashboard first, followed by the operational modules used to manage the platform.

1. **Dashboard**
   - Central overview of platform activity through dynamic statistics.
   - Reservation, customer, accommodation, revenue, occupancy and review indicators.
   - Charts that help the administrator follow revenue and reservation/occupancy trends.

2. **Customer management**
   - View customer contact and profile information.
   - Follow reservation history and customer activity from the administration interface.

3. **Reservation management**
   - List and inspect reservation records with related customer and accommodation information.
   - Follow reservation lifecycle and update reservation statuses.
   - Review and manage cancellation requests.

4. **Reservation calendar**
   - Calendar-based view of reservation activity.
   - Follow arrivals, departures and daily occupancy at a glance.

5. **Accommodation management**
   - Create, list and update accommodation records.
   - Manage descriptions, category, location, price, capacity, images and amenities.

6. **Category management**
   - Maintain the accommodation categories used across the platform.

7. **Amenity management**
   - Manage facilities that can be associated with accommodation listings.

8. **City and district management**
   - Maintain location records used by accommodation listings and discovery.

9. **Review management**
   - Inspect guest reviews and their related accommodation/customer information.
   - Moderate reviews through approval, hiding, editing and deletion workflows.

### AI-powered features and localization

Stayora integrates Gemini AI into two application workflows. These features are intended to reduce repetitive content work and make guest feedback easier to interpret.

**1. AI-assisted accommodation translation**
- Administrators can use the translation workflow for accommodation titles and descriptions.
- The AI service generates translated text for the supported language versions, helping keep listing content consistent across Turkish, English and German.
- The generated text can be used as translated listing content instead of manually translating each field from scratch.
- This AI content workflow is separate from the application's interface localization, which uses resource files (`.resx`).

**2. AI-assisted guest review analysis**
- Review analysis uses guest comments as input and presents AI-generated insights in the administration experience.
- It helps the administrator interpret the general tone and recurring feedback themes in reviews, rather than having to read every comment in isolation.
- The analysis is intended as decision support for understanding guest satisfaction; moderation and final administrative decisions remain with the administrator.

**3. Multilingual interface**
- The application interface supports Turkish (`tr-TR`), English (`en-US`) and German (`de-DE`).
- Shared interface text is maintained with ASP.NET Core resource files, while AI translation supports accommodation content.

> AI functionality requires the configured provider and a valid API credential. Review AI-generated translations and insights before relying on them. Never commit API keys or other secrets to source control.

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

### Administration panel — dashboard first

![Administration dashboard](MYAcademy_AirbnbProject/wwwroot/Images/Dashboard.png)

### Customer, reservation and calendar management

![Reservation management](MYAcademy_AirbnbProject/wwwroot/Images/Reservation.png)

![Reservation calendar](MYAcademy_AirbnbProject/wwwroot/Images/Calender.png)

### Accommodation and location management

![Accommodation management](MYAcademy_AirbnbProject/wwwroot/Images/Houses.png)

![Accommodation management — additional view](MYAcademy_AirbnbProject/wwwroot/Images/Houses2.png)

![Regional management and map](MYAcademy_AirbnbProject/wwwroot/Images/Regions.png)

### Visitor booking flow

![Visitor reservation form](MYAcademy_AirbnbProject/wwwroot/Images/Booking.png)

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

Stayora follows a layered ASP.NET Core MVC structure. Responsibilities are separated between HTTP request handling, DTOs, MongoDB document models, application services, mapping, Razor views and static assets.

### Solution structure

```text
Stayora/
├── .gitattributes
├── .gitignore
├── MYAcademy_AirbnbProject.slnx
├── .postman/
│   └── resources.yaml
├── postman/
│   ├── collections/
│   │   └── Performance Test Sample Collection/
│   └── globals/
└── MYAcademy_AirbnbProject/
    ├── Program.cs
    ├── SharedResource.cs
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── MYAcademy_AirbnbProject.csproj
    │
    ├── Controllers/
    │   ├── AdminLayoutController.cs
    │   ├── AdminLoginController.cs
    │   ├── AmenityController.cs
    │   ├── AppUserController.cs
    │   ├── BookingController.cs
    │   ├── CalendarController.cs
    │   ├── CategoryController.cs
    │   ├── CityController.cs
    │   ├── DistrictController.cs
    │   ├── ExploreController.cs
    │   ├── HomeController.cs
    │   ├── HouseController.cs
    │   ├── LanguageController.cs
    │   ├── ReservationController.cs
    │   ├── ReviewController.cs
    │   └── TranslationController.cs
    │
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
    │
    ├── Entities/
    │   ├── Admin.cs
    │   ├── Amenity.cs
    │   ├── AppUser.cs
    │   ├── Category.cs
    │   ├── City.cs
    │   ├── District.cs
    │   ├── House.cs
    │   ├── Reservation.cs
    │   └── Review.cs
    │
    ├── Mapping/
    │   └── GeneralMapping.cs
    │
    ├── Models/
    │   ├── ErrorViewModel.cs
    │   └── HomePageViewModel.cs
    │
    ├── Services/
    │   ├── Abstract/
    │   │   ├── IAdminService.cs
    │   │   ├── IAITranslationService.cs
    │   │   ├── IAmenityService.cs
    │   │   ├── IAppUserService.cs
    │   │   ├── ICalendarService.cs
    │   │   ├── ICategoryService.cs
    │   │   ├── ICityService.cs
    │   │   ├── IDashboardService.cs
    │   │   ├── IDistrictService.cs
    │   │   ├── IHouseService.cs
    │   │   ├── IReservationService.cs
    │   │   └── IReviewService.cs
    │   │
    │   └── Concrete/
    │       ├── AdminSeedService.cs
    │       ├── AdminService.cs
    │       ├── AITranslationService.cs
    │       ├── AmenityService.cs
    │       ├── AppUserService.cs
    │       ├── CalendarService.cs
    │       ├── CategoryService.cs
    │       ├── CityService.cs
    │       ├── DashboardService.cs
    │       ├── DistrictService.cs
    │       ├── HouseService.cs
    │       ├── ReservationService.cs
    │       └── ReviewService.cs
    │
    ├── Settings/
    │   └── MongoDbSettings.cs
    │
    ├── Resources/
    │   ├── SharedResource.resx
    │   ├── SharedResource.en-US.resx
    │   └── SharedResource.de-DE.resx
    │
    ├── ViewComponents/
    │   ├── AdminLayoutViewComponents/
    │   ├── CategoryViewComponents/
    │   └── ReviewViewComponents/
    │
    ├── Views/
    │   ├── AdminLayout/
    │   ├── AdminLogin/
    │   ├── Amenity/
    │   ├── AppUser/
    │   ├── Booking/
    │   ├── Calendar/
    │   ├── Category/
    │   ├── City/
    │   ├── District/
    │   ├── Explore/
    │   ├── Home/
    │   ├── House/
    │   ├── Reservation/
    │   ├── Review/
    │   └── Shared/
    │
    └── wwwroot/
        ├── css/
        ├── Images/
        ├── js/
        └── lib/
```

> Generated `bin/` and `obj/` build folders are intentionally omitted from this overview. Third-party library files under `wwwroot/lib/` are also grouped to keep the tree readable.

### Main folders and responsibilities

| Folder / file | Responsibility |
|---|---|
| `Program.cs` | Application startup, dependency injection, middleware and route configuration. |
| `Controllers/` | Receives HTTP requests, calls the relevant services and returns Razor views or action results. |
| `Dtos/` | Defines data contracts for create, update, detail, list and feature-specific operations. DTOs help avoid binding database entities directly to every view or request. |
| `Entities/` | Defines the main MongoDB document models, including houses, customers, reservations, reviews and location data. |
| `Services/Abstract/` | Contains service interfaces that describe the operations exposed to controllers. |
| `Services/Concrete/` | Contains the implementations of application operations and MongoDB-related workflows. |
| `Mapping/` | Holds AutoMapper configuration used to map between entities and DTOs. |
| `Models/` | Contains view models used to compose data for pages, such as the homepage. |
| `Settings/` | Holds strongly typed configuration models, including MongoDB settings. |
| `Resources/` | Contains shared localization resources for Turkish, English and German. |
| `ViewComponents/` | Provides reusable UI components, including admin layout elements and review-related components. |
| `Views/` | Contains Razor pages grouped by controller and feature. |
| `wwwroot/css/` | Contains application stylesheets. |
| `wwwroot/js/` | Contains client-side scripts for calendar, charts, district interactions, reservations and general UI behavior. |
| `wwwroot/Images/` | Stores project screenshots and image assets used by the application. |
| `wwwroot/lib/` | Contains client-side dependencies such as Bootstrap, jQuery and jQuery Validation. |

### Controller and feature organization

Controllers are grouped by application responsibility rather than placing all actions in a single controller.

- **Administration:** `AdminLoginController` handles administrator sign-in, while `AdminLayoutController` serves the administration layout and dashboard.
- **Dashboard:** `DashboardService` and `IDashboardService` provide the dashboard data workflow used by the dashboard interface.
- **Accommodation:** `HouseController` manages accommodation records; `ExploreController` serves discovery and detail pages.
- **Reservations:** `BookingController` handles the visitor booking flow, `ReservationController` handles reservation administration, and `CalendarController` provides calendar data.
- **Customers and reviews:** `AppUserController` manages customer records, while `ReviewController` handles review operations and moderation.
- **Catalog and locations:** `CategoryController`, `AmenityController`, `CityController` and `DistrictController` manage the supporting catalog and location data.
- **Language and AI translation:** `LanguageController` handles language selection, and `TranslationController` coordinates accommodation translation requests through the translation service.

### DTO organization

DTOs are separated by feature so that each workflow has clear request and response models.

- `HouseDtos/`: accommodation create, update, detail and result models.
- `ReservationDtos/`: guest reservation input, reservation creation options, detail, update and result models.
- `ReviewDtos/`: review create/update/result models, customer-enriched review data and review analysis response models.
- `CalendarDtos/`: calendar reservations, calendar data and calendar statistics.
- `DashboardDtos/`: dashboard result data.
- `TranslationDtos/`: accommodation translation request and response models.
- `ExploreDtos/`: visitor-facing discovery and accommodation detail view models.
- `AppUserDtos/`, `CategoryDtos/`, `AmenityDtos/`, `CityDtos/` and `DistrictDtos/`: feature-specific create, update, detail and list/result models.
- `AdminDtos/`: administrator login input.

### Service flow

A typical request follows this sequence:

```text
Browser
   │
   ▼
MVC Controller
   │
   ▼
Service Interface (Abstract)
   │
   ▼
Service Implementation (Concrete)
   │
   ▼
MongoDB Driver
   │
   ▼
MongoDB Database
```

The controller is responsible for coordinating the request and response. Business and data operations are delegated to services, while DTOs define the data passed between application layers. AutoMapper is used where entity-to-DTO or DTO-to-entity mapping is configured.

### AI service organization

AI translation is kept in its own service abstraction and implementation:

- `IAITranslationService.cs` defines the translation service contract.
- `AITranslationService.cs` implements the AI-assisted translation workflow.
- `TranslationController.cs` receives translation-related requests.
- `TranslateHouseRequestDto.cs` and `TranslateHouseResponseDto.cs` define the translation request and response data.
- The translation workflow is focused on accommodation content; interface text localization is maintained separately through `.resx` resource files.

Review analysis has its own DTOs under `ReviewDtos/`, including `ReviewAnalysisItemDto.cs` and `ReviewAnalysisResponseDto.cs`. Review-related UI components are grouped under `ReviewViewComponents/`.

### Razor view organization

The `Views/` directory follows the MVC convention: each controller's pages are stored in a matching folder. For example, `Views/House/` contains accommodation create, list and update pages; `Views/Reservation/` contains reservation list and cancellation request pages; and `Views/Review/` contains review create, list and update pages.

The shared administration shell is under `Views/AdminLayout/`. Reusable navbar, sidebar, style and script components are placed under `ViewComponents/AdminLayoutViewComponents/` and their Razor templates under `Views/Shared/Components/`.

### Front-end assets

- `calendar.js`: calendar interactions.
- `chart-config.js`: chart configuration.
- `district.js`: district-related client-side behavior.
- `reservation-list.js`: reservation list interactions and filtering.
- `site.js`: general visitor-side interactions.
- `stayora.css`, `site.css` and `district.css`: application styling.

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
