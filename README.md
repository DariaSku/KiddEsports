# KiddEsports Event Tracker

This project was developed for **Kidd Esports**, a junior Esports organisation that hosts about 12 competitive gaming events per year.  
The goal of the application is to replace handwritten and Excel records with a **Windows desktop application** backed by **SQL Server**, making it easier to manage team data, event results, and generate reports.

---

## Features Implemented

### Core Functionality
- **Team Management**
  - Create, view, update, and delete teams.
  - Store details: Team Name, Primary Contact, Phone, Email, Competition Points.

- **Event Management**
  - Create, view, update, and delete events.
  - Store details: Event Name, Location, Date.

- **Games Played**
  - Manage game details: Game Name, Game Type (Team / Solo).

- **Team Results**
  - Enter results by event, game, team, and opposing team.
  - Record outcomes: Win / Loss / Draw.
  - Automatically update competition points (+2 for Win, +1 for Draw).
  - Enter both teams and their results in a single action.

### Reporting & Export
- Reports available in-app:
  - Team Details (ordered by Competition Points).
  - Team Results (ordered by Event).
  - Team Results (ordered by Team).
- Reports can be filtered/searchable by Team Name.
- Export reports to **CSV** based on filters.

---

## Technical Requirements
- Windows Desktop Application.
- SQL Server relational database backend.
- CRUD functionality for Teams, Events, Games, Results.
- Reporting with filtering, sorting, and CSV export.

---

## Tech Stack
- **C# / .NET (WinForms or WPF)** – Application UI
- **SQL Server** – Database
- **Entity Framework (optional)** – Database interaction
- **CSV Export Utility** – Report export

---

## Example Workflow
1. Add teams with contact details.
2. Create new events and register games.
3. Enter match results → competition points update automatically.
4. Generate reports by Team or Event.
5. Export results to CSV for sharing or backup.

---

## License
MIT
