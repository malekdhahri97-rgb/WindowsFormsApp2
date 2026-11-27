# University Clubs - Windows Forms (.NET Framework 4.7.2) - Sprint 1

Desktop application for the Scrum project, **Sprint 1: Foundations, club discovery and administration** (US1 to US9), organised in **MVC**.
Sprints 2 and 3 are not implemented yet.

| Folder | Role | Content |
|---|---|---|
| `Models/` | **M** | `User` (table Student of the MLD), `Category`, `Club` |
| `Views/` | **V** | One Windows Form / UserControl per screen, each with its designer file (`X.Designer.cs`) and its code-behind (`X.cs`) |
| `Controllers/` | **C** | `AuthController` (US1), `ClubController` (US2 to US6), `AdminController` (US7 to US9) |
| `Helpers/` | | `Db`, `DbInit` (creates the database), `Session`, `UI`, `Files`, `PasswordHasher` |
| `Database/schema.sql` | | Tables Student, Category, Club - same names as the MLD |

## Where is each user story?

| US | Actor | Screen (Views) | Controller |
|---|---|---|---|
| US1 Log in, role-based access | User | `LoginForm`, `MainForm` (menu by role) | `AuthController` |
| US2 View the club list | Student | `ClubsView` | `ClubController.GetApproved` |
| US3 Search and filter by category | Student | `ClubsView` (search bar + category list) | `ClubController.GetApproved` |
| US4 View club details | Student | `ClubDetailsForm` | `ClubController.GetById` |
| US5 Create a club (submitted for approval) | Club Manager | `ManagerClubsView`, `ClubEditForm` | `ClubController.Create` |
| US6 Edit club information | Club Manager | `ManagerClubsView`, `ClubEditForm` | `ClubController.Update` |
| US7 Validate (approve / reject) club requests | Admin | `PendingClubsView` | `AdminController.GetPending`, `Decide` |
| US8 Manage clubs (edit, suspend, delete) | Admin | `AdminClubsView`, `ClubEditForm` | `AdminController.UpdateClub`, `SetSuspended`, `DeleteClub` |
| US9 Assign / remove club managers | Admin | `ClubManagersView` | `AdminController.AssignManager`, `RemoveManager` |

## Run it
1. Open `WindowsFormsApp2.sln` in Visual Studio and press **F5**.
2. The first start creates the database **UniversityClubs** on SQL Server **LocalDB** with the tables and demo data.
   If a database from the previous version of the project exists (table `AppUser`), it is rebuilt automatically with the new names.

| Role | Email | Password |
|---|---|---|
| Admin | admin@univ.tn | Admin123! |
| Club Manager | manager@univ.tn | Manager123! |
| Club Manager (2nd, for US9) | manager2@univ.tn | Manager123! |
| Student | student@univ.tn | Student123! |

There is no registration screen: accounts are created by `DbInit.Seed()` (the four demo accounts above).

Cannot connect to SQL Server? Install **SQL Server Express LocalDB** (Visual Studio Installer > Individual components) or create `dbserver.txt` next to the .exe containing your server name (e.g. `.\SQLEXPRESS`).

Do not edit `X.Designer.cs` by hand if you use the Visual Studio designer: change the layout in the designer, the behaviour in `X.cs`.
