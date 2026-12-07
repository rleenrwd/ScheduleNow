# ScheduleNow

ScheduleNow is a desktop scheduling and customer management application designed for consulting organizations operating across multiple geographic locations and time zones.

Built with C#, Windows Forms, and MySQL, the application provides centralized customer management, appointment scheduling, calendar-based appointment viewing, operational reporting, and user activity tracking.

## Application Screenshots

### Login

![Login](screenshots/login.png)

### Main Menu

![Main Menu](screenshots/main.png)

### Customer Management

![Customer Management](screenshots/customerManagement.png)

### Appointment Management

![Appointment Management](screenshots/appointments.png)

### Calendar

![Calendar](screenshots/calendar.png)

### Reporting

![Reporting](screenshots/reports.png)

## Features

### Authentication and Localization

- Database-backed user authentication.
- English and Dutch login interface localization.
- Automatic language detection based on system culture.
- Local time zone detection.
- User session management.
- Login activity tracking.

### Customer Management

- Create, view, update, and delete customer records.
- Manage customer addresses, cities, and countries.
- Required-field and phone number validation.
- Transaction-based database operations.
- Referential integrity protection.
- Database exception handling.

### Appointment Management

- Create, view, update, and delete appointments.
- Associate appointments with customers and consultants.
- Categorize appointments by type.
- Enforce business hours of Monday through Friday, 9:00 AM to 5:00 PM Eastern Time.
- Prevent overlapping appointments.
- Validate appointment start and end times.
- Store appointment timestamps in UTC.
- Automatically convert timestamps to the user's local time zone.
- Account for daylight saving time.
- Display notifications for upcoming appointments within 15 minutes of login.

### Calendar

- Interactive monthly calendar.
- Date-specific appointment filtering.
- Localized appointment start and end times.

### Reporting

- **Appointment Types by Month:** Aggregates appointment counts by year, month, and type.
- **Consultant Schedule:** Displays scheduled appointments organized by consultant.
- **Appointments by Customer:** Aggregates appointment counts for each customer.

Reports are generated using LINQ, lambda expressions, and collection transformations.

### Activity Logging

- Records successful user logins.
- Captures usernames and UTC timestamps.
- Maintains persistent login history.

## Technology Stack

| Technology | Purpose |
| --- | --- |
| C# | Application development |
| .NET Framework 4.7.2 | Application runtime |
| Windows Forms | Desktop user interface |
| MySQL | Relational database |
| ADO.NET | Database connectivity and operations |
| MySql.Data | MySQL database provider |
| SQL | Data retrieval and manipulation |
| LINQ | Reporting and data transformations |
| NuGet | Dependency management |
| Visual Studio | Development environment |
| Git | Version control |

## Application Architecture

ScheduleNow separates presentation logic, database operations, reporting, and shared application functionality into dedicated components.

### Presentation Layer

Windows Forms provides the graphical user interface for authentication, customer management, appointment scheduling, calendar navigation, and reporting.

### Data Access Layer

Dedicated repository classes manage database operations, including:

- Database connection management.
- Parameterized SQL queries.
- Customer and appointment CRUD operations.
- Transaction management.
- Relational data retrieval.
- Database resource management.

### Service Layer

The service layer manages reporting functionality, including data aggregation, grouping, sorting, and collection transformations.

### Application Helpers

Reusable helper components provide shared functionality for:

- Time zone conversion.
- User session management.
- Login activity logging.

## Project Structure

```text
ScheduleNow/
├── database/
│   ├── 01_create_schema.sql
│   └── 02_seed_data.sql
├── ScheduleNow/
│   ├── Data/
│   ├── Helpers/
│   ├── Services/
│   ├── Properties/
│   ├── App.config
│   ├── App.local.example.config
│   ├── Program.cs
│   ├── ScheduleNow.csproj
│   └── Windows Forms application files
├── .gitignore
├── README.md
└── ScheduleNow.sln
```

## Database Architecture

ScheduleNow utilizes a relational MySQL database consisting of six interconnected tables.

| Table | Responsibility |
| --- | --- |
| country | Country information |
| city | Cities associated with countries |
| address | Customer addresses and contact information |
| customer | Customer records |
| user | Application users and consultants |
| appointment | Scheduled customer appointments |

### Entity Relationships

```mermaid
erDiagram
    COUNTRY ||--o{ CITY : contains
    CITY ||--o{ ADDRESS : contains
    ADDRESS ||--o{ CUSTOMER : associated_with
    CUSTOMER ||--o{ APPOINTMENT : schedules
    USER ||--o{ APPOINTMENT : manages
```

Primary keys, foreign keys, and relational constraints maintain consistency and integrity across related records.

## Technical Highlights

### Parameterized SQL

Database operations utilize parameterized SQL commands to reduce SQL injection risk and safely process user-provided values.

### Database Transactions

Customer creation and update operations utilize database transactions to maintain consistency across related records. Failed operations are rolled back to prevent partially completed database changes.

### Time Zone Management

Appointment timestamps are stored in UTC and converted to the user's local time zone for display. Business-hour validation is performed against Eastern Time independently of the user's location.

This approach supports consistent scheduling across geographic regions while accounting for daylight saving time.

### Business Rule Enforcement

Appointment scheduling operations enforce business-hour restrictions, weekday scheduling, valid appointment durations, and overlap prevention.

### Exception Handling

Database operations and user interactions incorporate exception handling to provide meaningful feedback and maintain application stability.

### Configuration Management

Database connection settings are externalized into a local configuration file, allowing environment-specific configuration without modifying application source code.

Database credentials and runtime logs are excluded from version control.

### Database Access Control

The application supports a dedicated MySQL account with restricted permissions, following the principle of least privilege.

## Getting Started

### Prerequisites

- Windows operating system.
- Visual Studio with the .NET desktop development workload.
- .NET Framework 4.7.2 Developer Pack.
- MySQL Server.
- MySQL Workbench or another MySQL database client.
- Git.

### 1. Clone the Repository

Clone the repository to your local development environment.

### 2. Initialize the Database

The `database/` directory contains the following initialization scripts:

| Script | Description |
| --- | --- |
| `01_create_schema.sql` | Creates the database schema, tables, and relational constraints. |
| `02_seed_data.sql` | Populates the database with demonstration records. |

For a fresh installation, execute the scripts in numerical order using MySQL Workbench.

### 3. Create a Database Account

Create a dedicated MySQL account for the application.

Replace `YOUR_SECURE_PASSWORD` with your own password before executing the following SQL statements:

```sql
CREATE USER 'schedulenow_app'@'localhost'
IDENTIFIED BY 'YOUR_SECURE_PASSWORD';

GRANT SELECT, INSERT, UPDATE, DELETE
ON client_schedule.*
TO 'schedulenow_app'@'localhost';
```

### 4. Configure the Database Connection

Navigate to the inner `ScheduleNow/` project directory.

Copy `App.local.example.config` and rename the copied file to `App.local.config`.

Update the connection string with your local database credentials.

```xml
<connectionStrings>
  <add name="ScheduleNowDb"
       connectionString="Server=127.0.0.1;Port=3306;Database=client_schedule;Uid=schedulenow_app;Pwd=YOUR_SECURE_PASSWORD;"
       providerName="MySql.Data.MySqlClient" />
</connectionStrings>
```

The local configuration file is excluded from version control.

### 5. Restore Dependencies

Open `ScheduleNow.sln` in Visual Studio and restore the solution's NuGet packages.

### 6. Build and Run

1. Open the solution in Visual Studio.
2. Select **Build > Rebuild Solution**.
3. Press **F5** to launch the application.

## Demonstration Credentials

| Field | Value |
| --- | --- |
| Username | `test` |
| Password | `test` |

These credentials are intended for local demonstration purposes.

## Activity Logging

Successful login activity is recorded in `Login_History.txt`, located in the application's runtime output directory.

Example log entry:

```text
2026-12-07 18:30:00 UTC - test
```

New entries are appended to preserve historical login activity.

## Development Environment

| Component | Version |
| --- | --- |
| Visual Studio | 2026 |
| .NET Framework | 4.7.2 |
| MySQL Server | 9.7 |
| MySql.Data | 8.0.21 |

## Project Background

ScheduleNow was developed as part of the Advanced C# coursework.

The project demonstrates practical experience in:

- Object-oriented programming.
- Desktop application development.
- Relational database integration.
- SQL and ADO.NET.
- Repository-based data access.
- Database transaction management.
- Business rule implementation.
- Globalization and localization.
- Time zone management.
- LINQ and operational reporting.
- Exception handling.
- Application configuration management.
