# Elevate Workforce Solutions â€” JobSeeker_Suyal

An ASP.NET Core MVC job portal built for the Unit 22 Application Development assignment.
The application connects job seekers with hiring companies and gives administrators the tools
to moderate accounts and vacancies.

- **Framework:** ASP.NET Core MVC on .NET 10
- **Language:** C# 14, Razor views, custom CSS and vanilla JavaScript
- **Data:** Entity Framework Core 10 (code-first), SQL Server LocalDB
- **Identity:** ASP.NET Core Identity with a custom `User` inheritance hierarchy
- **Tests:** xUnit with EF Core InMemory and a fake file-storage service

---

## 1. Solution layout

```
Application Development/
â”œâ”€â”€ JobSeeker_Suyal.slnx              Solution containing both projects
â”œâ”€â”€ JobSeeker_Suyal/                  ASP.NET Core MVC web application
â”‚   â”œâ”€â”€ Controllers/                  Home, Account, Jobs, Applications, Dashboard, Admin
â”‚   â”œâ”€â”€ Models/
â”‚   â”‚   â”œâ”€â”€ Entities/                 User hierarchy, Job, JobApplication, Category
â”‚   â”‚   â”œâ”€â”€ Enums/                    JobType, ApplicationStatus, RoleNames
â”‚   â”‚   â”œâ”€â”€ Common/                   PaginatedList, JobQuery, ApplicationResult
â”‚   â”‚   â””â”€â”€ ViewModels/               Screen-specific models
â”‚   â”œâ”€â”€ Data/
â”‚   â”‚   â”œâ”€â”€ AppDbContext.cs           EF Core context and entity configuration
â”‚   â”‚   â”œâ”€â”€ DbSeeder.cs               Roles, demo accounts, jobs and applications
â”‚   â”‚   â”œâ”€â”€ Migrations/               Code-first migration
â”‚   â”‚   â””â”€â”€ Repositories/             IJobRepository, IApplicationRepository, ICategoryRepository
â”‚   â”œâ”€â”€ Services/                     Business rules and file storage abstraction
â”‚   â”œâ”€â”€ Helpers/                      Display extensions, SVG icons, safe text rendering
â”‚   â”œâ”€â”€ Views/                        Razor views and shared partials
â”‚   â”œâ”€â”€ wwwroot/css/site.css          Complete responsive design system
â”‚   â”œâ”€â”€ wwwroot/js/site.js            Progressive enhancement only
â”‚   â””â”€â”€ App_Data/cvs/                 Private CV storage (outside wwwroot)
â”œâ”€â”€ JobSeeker_Suyal.Tests/            xUnit test project (24 tests)
â””â”€â”€ docs/DESIGN.md                    Software design document and UML diagrams
```

---

## 2. Running the application

### Prerequisites

- .NET 10 SDK (built and tested with `10.0.401`)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- Optional: `dotnet-ef` global tool for database commands

### First run

```powershell
# from the Application Development folder
dotnet restore JobSeeker_Suyal.slnx
dotnet run --project JobSeeker_Suyal\JobSeeker_Suyal.csproj --launch-profile http
```

Open <http://localhost:5208>.

On startup the application:

1. applies any pending EF Core migration,
2. creates the `JobSeekerSuyalDb` database if it does not exist,
3. seeds roles, fifty companies, fifty job seeker accounts, ten categories, fifty vacancies
   and ten sample applications.

No manual SQL script is required. The connection string lives in
`JobSeeker_Suyal/appsettings.json`.

### Reset the demo database

```powershell
dotnet ef database drop --project JobSeeker_Suyal --force
dotnet run --project JobSeeker_Suyal\JobSeeker_Suyal.csproj --launch-profile http
```

### Run the tests

```powershell
dotnet test JobSeeker_Suyal.slnx
```

The test suite does not need SQL Server. It uses a unique EF Core InMemory database per test and a
fake `IFileStorage`, so no real files are written.

---

## 3. Demo accounts

| Role | Email | Password |
|---|---|---|
| Administrator | `admin@elevate.test` | `Admin@123` |
| Company A | `companya@test.com` | `Company@123` |
| Company B | `companyb@test.com` | `Company@123` |
| Job seeker 1 | `seeker1@test.com` | `Seeker@123` |
| Job seeker 2 | `seeker2@test.com` | `Seeker@123` |

### Seeded content

The seeder creates **50 companies**, **50 job seeker accounts** and **50 vacancies**. The named
demo accounts below are always created first; the remaining rows are generated with the same
password policy so the portal has enough volume to exercise pagination and the admin screens.

- **Companies** â€” 50 in total. `companya@test.com` and `companyb@test.com` are the curated demo
  companies; `company03@test.com` to `company50@test.com` are generated employers across
  Kathmandu, Lalitpur, Pokhara, Chitwan, Butwal, Biratnagar and other cities.
- **Job seekers** â€” 50 in total. `seeker1@test.com` and `seeker2@test.com` are the curated demo
  seekers; `seeker03@test.com` to `seeker50@test.com` are generated profiles with varied
  headlines and skills.
- **Company A** â€” 12 curated vacancies: 10 open, 1 closed/draft and 1 expired.
- **Company B** â€” 2 curated open vacancies.
- **Generated vacancies** â€” 36 open roles spread across the remaining companies, bringing the
  total to 50 vacancies. 48 are open, so the public list shows 10 per page across 5 pages
  (`/Jobs?page=5` shows the final 8).
- **Applications** â€” 10 records spread across Pending, UnderReview, Shortlisted, Accepted,
  Rejected and Withdrawn, each with a generated valid PDF CV.
- **Categories** â€” Information Technology, Design, Sales & Marketing, Customer Service,
  Hospitality, Finance, Education, Healthcare, Engineering and Administration.

Generated company and seeker accounts use the same passwords as the demo accounts:
`Company@123` and `Seeker@123`.

Passwords follow the configured policy: at least 8 characters with uppercase, lowercase,
a digit and a non-alphanumeric character.

---

## 4. Features

### Public

- Editorial home page with live statistics, category browsing, featured vacancies and search.
- Paginated job listings (10 per page) with keyword, category, location and employment-type filters.
- Job details, company summary, similar roles and an apply call to action.
- Home, About, Contact, Privacy, error and status-code pages.
- Contact form with server-side validation and anti-forgery protection.

### Job seeker

- Register, sign in, sign out.
- Apply once per vacancy with an optional cover note and a PDF CV (maximum 2 MB).
- Duplicate applications and applications to closed or expired vacancies are rejected server-side.
- Personal dashboard with application counts and recommended open roles.
- Full application history with status badges and the option to withdraw where allowed.
- Download the CV attached to an application.

### Company

- Register a company account with a company name, location, website and description.
- Company dashboard with vacancy, application and hiring-funnel summaries.
- Create, edit and delete **only its own** vacancies.
- **Job posting payment (Khalti):** the first 3 job posts per company are free. From the 4th post onward, the company must pay via Khalti (ePayment sandbox) before the vacancy is published. For testing the fee is set to **1 paisa (Rs 0.01)**.
- On payment, the vacancy is saved as a pending payment record and is published only after Khalti lookup verifies `status=Completed` and the paid amount matches the configured fee (idempotent callback).
- View applicants for its own vacancies, read cover notes, download CVs and change status.
- Ownership is checked in the service layer (`Company.CanManage`) as well as the controller.

### Administrator

- Platform overview with account, company, vacancy and application totals.
- Search and filter accounts by type or inactive status.
- Deactivate and reactivate accounts; the last active administrator cannot be removed.
- Deactivated users are rejected on the next request even if they still hold a cookie.
- Search, close, reopen and delete any vacancy.

---

## 5. Requirement coverage (FR1â€“FR13)

| Requirement | Implementation |
|---|---|
| FR1 Registration | `AccountController.RegisterSeeker` / `RegisterCompany`, custom Razor registration page |
| FR2 Login | `AccountController.Login`, Identity cookie with lockout after five failures |
| FR3 Logout | POST-only `AccountController.Logout` with anti-forgery token |
| FR4 Role-based access | `[Authorize(Roles = ...)]` plus dashboard redirection by account type |
| FR5 Paginated listings | `PaginatedList<T>`, `_Pager` partial, 10 jobs per page |
| FR6 Company job CRUD | `JobsController` create/edit/delete with ownership enforcement |
| FR7 Apply with cover note and PDF CV | `ApplicationsController.Apply`, `ApplicationService`, `LocalFileStorage` |
| FR8 Company application dashboard | `ApplicationsController.ForJob`, `DashboardController.Company` |
| FR9 Search and filters | `JobQuery` and `JobRepository.SearchAsync` |
| FR10 Seeker application history | `ApplicationsController.MyApplications`, `DashboardController.Seeker` |
| FR11 Admin user management | `AdminController.Users` / `ToggleUser` |
| FR12 Admin job management | `AdminController.Jobs` / `ToggleJob` / `DeleteJob` |
| FR13 Public pages | `HomeController` Index, About, Contact and Privacy |

---

## 6. Architecture and design

The application follows strict MVC with an additional repository and service layer:

- **Controllers** handle HTTP concerns, authentication, model validation and view selection.
- **Services** hold business rules and ownership checks.
- **Repositories** isolate EF Core queries behind interfaces.
- **Views** are strongly typed and contain no business logic.
- **Domain entities** encapsulate behaviour such as `User.GetDisplayName()`, `Job.IsOpen`,
  `Company.CanManage(Job)`, `JobSeeker.Owns(JobApplication)` and `JobApplication.Withdraw()`.

Key security decisions:

- ASP.NET Core Identity password hashing and lockout.
- Role claims supplied by `AppUserClaimsPrincipalFactory`.
- Anti-forgery tokens on every state-changing form.
- Ownership validated in the service layer, not only in the interface.
- CVs stored outside `wwwroot` in `App_Data/cvs` with random file names.
- Uploads validated by size, extension, content type and the `%PDF-` file signature.
- Deactivated accounts rejected during cookie validation.
- Closed and expired vacancies hidden from the public, except from their owner and administrators.

The full class diagram, ERD, use case, sequence diagrams and security notes are in
[`docs/DESIGN.md`](docs/DESIGN.md).

---

## 7. Testing

`JobSeeker_Suyal.Tests` contains 24 xUnit tests covering:

- `Job.IsOpen` / `IsExpired` rules and reopening expired jobs.
- `Company.CanManage` and polymorphic `GetDisplayName`.
- Application withdrawal and status-change guards.
- Pagination (unit fixture): 12 open jobs â†’ 10 on page 1 and 2 on page 2.
- Page-number clamping and keyword/category/location/type filters.
- Job creation ownership, update/delete rejection for another company.
- CV file cleanup when a vacancy is deleted.
- Application rejection for closed/expired jobs and duplicate applications.
- Successful application persistence with a private CV path.
- Status changes and applicant lists restricted to the owning company.

Last run: **30 passed, 0 failed** (includes Khalti posting-payment/quota tests).

---

## 8. Notes and limitations

- The contact form logs enquiries to the application log instead of sending email, which keeps the
  assignment self-contained. A production deployment would use an email provider.
- Seeding is idempotent: startup ensures the named demo accounts exist and tops the generated
  companies, job seekers and vacancies up to fifty each without duplicating existing rows.
- The `App_Data/cvs` folder is intentionally excluded from source control and from the submission
  archive; the seeder recreates sample CV files on first run.
- The UI is designed mobile-first and works without JavaScript; the script only adds navigation,
  filter, flash-message and file-label conveniences.

---

## 9. Khalti job-posting payment (test mode)

**Rule:** first **3** job posts per company are free. The **4th and later** posts require payment before publishing.

**Price (for testing):** `1` paisa = `Rs 0.01` (`PostingFeePaisa: 1`).

**How it works:**
1. A company with 3+ existing posts submits the "Post a vacancy" form.
2. The server stores the vacancy draft in a `JobPostingPayments` record (status `Pending`) and calls Khalti `epayment/initiate/`.
3. The company is redirected to Khalti's payment page.
4. On return (`/Jobs/PaymentCallback?pidx=...`), the server calls Khalti `epayment/lookup/` and only creates the `Job` when lookup reports `Completed` and the amount matches (1 paisa). The callback is idempotent (a completed pidx will not create duplicate jobs).

**Configure (Khalti sandbox):**
1. Get a sandbox merchant secret key from Khalti's test merchant dashboard (sandbox).
2. Set it in `JobSeeker_Suyal/appsettings.json` (or `appsettings.Development.json` / user-secrets):

```json
"Khalti": {
  "SecretKey": "<your_test_secret_key>",
  "BaseUrl": "https://dev.khalti.com/api/v2/",
  "WebsiteUrl": "http://localhost:5208/",
  "PostingFeePaisa": 1,
  "FreeJobPosts": 3
}
```

Notes:
- Use the **secret key** (server-side) for the `Authorization: Key <secret_key>` header; do not expose it in client-side code.
- `WebsiteUrl` must be a valid URL; for local testing `http://localhost:5208/` is fine.
- Keep `PostingFeePaisa` at `1` for safe sandbox testing (minimum practical amount). Change only if you intentionally want a real price.
- The migration `AddJobPostingPayments` creates the `JobPostingPayments` table (applied automatically on startup via `Database.MigrateAsync()`).


