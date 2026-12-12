# Software Design Document — Elevate Workforce Solutions

**Application:** `JobSeeker_Suyal`
**Unit:** 22 Application Development
**Student:** Suyal Jayana
**Stack:** ASP.NET Core MVC (.NET 10), C# 14, Razor, Entity Framework Core 10, SQL Server LocalDB, ASP.NET Core Identity, xUnit

---

## 1. Purpose and design goals

Elevate Workforce Solutions is a job portal with three kinds of account: job seekers, hiring
companies and platform administrators. The design has to satisfy the functional requirements
(FR1–FR13), demonstrate object-oriented programming, and keep the code testable without a web
server or a SQL Server instance.

The design is driven by five goals:

1. **Correct business rules in one place.** Rules such as "a company may only edit its own
   vacancies" and "a vacancy is open only while it is active and not past its deadline" live in
   the domain model and service layer, never only in a Razor page.
2. **Separation of concerns.** Controllers handle HTTP, services hold use cases, repositories
   wrap EF Core, views render read models.
3. **Security by default.** Identity for authentication, role attributes for authorisation,
   anti-forgery tokens on every state-changing form, ownership checks in services, private CV
   storage and server-side upload validation.
4. **Testability.** Services depend on interfaces (`IJobRepository`, `IFileStorage`), so the test
   project can run against EF Core InMemory and a fake file store.
5. **Demonstrable OOP.** An abstract `User` class, three concrete subclasses, polymorphism through
   `GetDisplayName()`, encapsulation through `Job.IsOpen`, `Company.CanManage()` and
   `JobApplication.Withdraw()`.

---

## 2. Architectural overview

The application is a classic MVC monolith with two extra layers. Dependencies point inward:
controllers know services, services know repository and storage interfaces, and the data layer
implements those interfaces.

| Layer | Responsibility | Key types |
|---|---|---|
| Presentation | Routing, model binding, validation display, view selection | `Controllers/*`, `Views/**`, `wwwroot/css/site.css` |
| Application / service | Use cases, ownership checks, orchestration, file validation | `JobService`, `ApplicationService`, `DashboardService`, `LocalFileStorage` |
| Domain | Entities, invariants, computed rules, enums | `User`, `JobSeeker`, `Company`, `Admin`, `Job`, `JobApplication`, `Category` |
| Data access | EF Core queries and persistence behind interfaces | `IJobRepository`, `IApplicationRepository`, `ICategoryRepository`, `AppDbContext` |
| Cross-cutting | Identity, claims, anti-forgery, logging, error pages | `AppUserClaimsPrincipalFactory`, `Program.cs`, `_Layout.cshtml` |

```mermaid
flowchart TB
    subgraph Client
        Browser["Browser<br/>HTML · CSS · small JS file"]
    end

    subgraph Web["ASP.NET Core MVC"]
        Routing["Routing + middleware<br/>authentication · anti-forgery · exception handler"]
        Controllers["Controllers<br/>Home · Account · Jobs · Applications · Dashboard · Admin"]
        Views["Razor Views<br/>strongly typed read models"]
        Services["Service layer<br/>JobService · ApplicationService · DashboardService"]
        Repos["Repository interfaces<br/>IJobRepository · IApplicationRepository · ICategoryRepository"]
        Domain["Domain entities<br/>User hierarchy · Job · JobApplication · Category"]
    end

    subgraph Infra["Infrastructure"]
        EF["AppDbContext + EF Core 10"]
        Storage["LocalFileStorage<br/>App_Data/cvs"]
        Identity["ASP.NET Core Identity<br/>Users · Roles · UserRoles"]
    end

    DB[("SQL Server LocalDB<br/>JobSeekerSuyalDb")]

    Browser --> Routing
    Routing --> Controllers
    Controllers --> Views
    Controllers --> Services
    Services --> Domain
    Services --> Repos
    Repos --> EF
    Identity --> EF
    Services --> Storage
    EF --> DB

    style Web fill:#f6f1e6,stroke:#0f4c4c,color:#0b2f2f
    style Infra fill:#e7efec,stroke:#0f4c4c,color:#0b2f2f
    style Domain fill:#fff7e6,stroke:#b7791f,color:#3d2b00
```

### Why repository and service layers?

- **Repositories** isolate query shape (paging, filtering, eager loading) from business rules. The
  interface makes the service layer independent of EF Core.
- **Services** are the only place that enforces "who may do what". A future API controller or a
  background job can reuse the same rules.
- **View models** keep entities out of form binding and prevent over-posting (for example, a
  company cannot post its own `CompanyId` when creating a vacancy).

---

## 3. Domain model (UML class diagram)

### 3.1 Account hierarchy

`User` is abstract and derives from `IdentityUser`. `JobSeeker`, `Company` and `Admin` add their
own fields and override two abstract members. EF Core maps the hierarchy with **table-per-hierarchy
(TPH)**: one `Users` table with a `Discriminator` column.

```mermaid
classDiagram
    direction TB

    class IdentityUser {
        <<framework>>
        +string Id
        +string? UserName
        +string? Email
        +string? PasswordHash
    }

    class User {
        <<abstract>>
        +string FullName
        +bool IsActive
        +DateTime CreatedAt
        +DateTime? LastLoginAt
        +string AccountType*
        +string GetDisplayName()*
    }

    class JobSeeker {
        +string? Headline
        +string? Skills
        +string? Bio
        +List~JobApplication~ Applications
        +string AccountType
        +string GetDisplayName()
        +bool Owns(JobApplication application)
    }

    class Company {
        +string CompanyName
        +string Location
        +string? Website
        +string? Description
        +List~Job~ Jobs
        +string AccountType
        +string GetDisplayName()
        +bool CanManage(Job job)
    }

    class Admin {
        +string? Department
        +string AccountType
        +string GetDisplayName()
    }

    IdentityUser <|-- User
    User <|-- JobSeeker
    User <|-- Company
    User <|-- Admin

    JobSeeker "1" o-- "0..*" JobApplication : submits
    Company "1" o-- "0..*" Job : publishes
```

**Polymorphism.** `GetDisplayName()` is called through the `User` base type in the admin user list,
the CV download check and `ApplicationSummaryViewModel.FromEntity`. Each subclass returns the
right public name: the person's full name, the company name, or the administrator's name. This is
the required OOP demonstration and avoids `if (user is Company)` checks scattered through the UI.

**Encapsulation.** `Company.CanManage(job)` is the single ownership rule. `JobSeeker.Owns(application)`
is the single "this application belongs to me" rule. Services call these methods rather than
re-implementing string comparisons.

### 3.2 Vacancies and applications

```mermaid
classDiagram
    direction TB

    class Job {
        +int Id
        +string Title
        +string Description
        +string? Requirements
        +string Location
        +JobType JobType
        +decimal? SalaryMin
        +decimal? SalaryMax
        +int CategoryId
        +string CompanyId
        +DateTime Deadline
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +bool IsOpen
        +bool IsExpired
        +void Close()
        +void Reopen()
        +void UpdateDetails(title, description, location, deadline)
    }

    class JobApplication {
        +int Id
        +int JobId
        +string JobSeekerId
        +string? CoverNote
        +string? CvFilePath
        +string? CvOriginalName
        +ApplicationStatus Status
        +DateTime AppliedAt
        +DateTime UpdatedAt
        +bool HasCv
        +bool IsWithdrawn
        +void ChangeStatus(ApplicationStatus status)
        +void Withdraw()
    }

    class Category {
        +int Id
        +string Name
        +string Slug
        +string? Description
        +string? IconKey
    }

    Company "1" --> "0..*" Job : publishes
    Category "1" --> "0..*" Job : groups
    Job "1" --> "0..*" JobApplication : receives
    JobSeeker "1" --> "0..*" JobApplication : submits
```

`IsOpen` is a computed, non-mapped property:

```csharp
public bool IsOpen => IsActive && Deadline.Date >= DateTime.UtcNow.Date;
```

It guarantees that closed and expired vacancies are treated the same way by the listing query,
the details page and `ApplicationService.ApplyAsync`.

`JobApplication.ChangeStatus` rejects the `Withdrawn` value (withdrawal has its own method) and
refuses to change a withdrawn application. `Withdraw` refuses to withdraw an accepted offer.
Those guards are unit-tested directly and are also caught by the service layer so the user sees a
friendly message instead of an exception.

### 3.3 Service and repository contracts

```mermaid
classDiagram
    direction LR

    class IJobService {
        <<interface>>
        +SearchAsync(JobQuery, int, int) PaginatedList
        +GetDetailsAsync(int) Job
        +GetOwnedJobAsync(int, Company) Job
        +CreateAsync(JobFormViewModel, Company) Job
        +UpdateAsync(int, JobFormViewModel, Company) bool
        +DeleteAsync(int, Company) bool
        +SetActiveAsync(int, bool) bool
    }

    class IApplicationService {
        <<interface>>
        +ApplyAsync(int, JobSeeker, string, IFormFile) ApplicationResult
        +WithdrawAsync(int, JobSeeker) bool
        +UpdateStatusAsync(int, Company, ApplicationStatus) bool
        +GetJobApplicationsAsync(int, Company) IReadOnlyList
    }

    class IDashboardService {
        <<interface>>
        +GetHomeAsync() HomeViewModel
        +GetCompanyDashboardAsync(Company) CompanyDashboardViewModel
        +GetSeekerDashboardAsync(JobSeeker) SeekerDashboardViewModel
        +GetAdminDashboardAsync() AdminDashboardViewModel
    }

    class IJobRepository {
        <<interface>>
        +SearchAsync(JobQuery, int, int, CancellationToken) PaginatedList
        +GetByIdAsync(int, bool) Job
        +GetByCompanyAsync(string) IReadOnlyList
        +GetFeaturedAsync(int) IReadOnlyList
        +CountOpenAsync() int
        +AddAsync(Job) Task
        +UpdateAsync(Job) Task
        +DeleteAsync(Job) Task
    }

    class IApplicationRepository {
        <<interface>>
        +GetByJobAndSeekerAsync(int, string) JobApplication
        +GetBySeekerAsync(string) IReadOnlyList
        +GetByCompanyAsync(string) IReadOnlyList
        +GetCvPathsByJobAsync(int) IReadOnlyList
        +AddAsync(JobApplication) Task
        +UpdateAsync(JobApplication) Task
    }

    class IFileStorage {
        <<interface>>
        +SavePdfAsync(IFormFile, CancellationToken) StoredFile
        +GetPhysicalPath(string) string
        +Exists(string) bool
        +Delete(string) void
    }

    class JobService
    class ApplicationService
    class DashboardService
    class LocalFileStorage

    IJobService <|.. JobService
    IApplicationService <|.. ApplicationService
    IDashboardService <|.. DashboardService
    IFileStorage <|.. LocalFileStorage

    JobService --> IJobRepository
    JobService --> ICategoryRepository
    JobService --> IApplicationRepository
    JobService --> IFileStorage
    ApplicationService --> IApplicationRepository
    ApplicationService --> IJobRepository
    ApplicationService --> IFileStorage
    DashboardService --> IJobRepository
    DashboardService --> IApplicationRepository
```

`IFileStorage` is the seam that lets tests use a fake instead of writing to `App_Data/cvs`.
`ApplicationResult` is a small record (`Success`, `Error`, `Application`) so expected failures such
as a duplicate application are values, not exceptions.

---

## 4. Database design (ER diagram)

The schema is produced by a single code-first migration (`20261206100359_InitialCreate`). Identity
tables are renamed to friendly names, and inheritance is stored in `Users`.

```mermaid
erDiagram
    Users {
        nvarchar Id PK
        nvarchar Discriminator
        nvarchar Email UK
        nvarchar UserName
        nvarchar PasswordHash
        nvarchar FullName
        bit IsActive
        datetime2 CreatedAt
        datetime2 LastLoginAt
        nvarchar CompanyName "Company only"
        nvarchar Location "Company only"
        nvarchar Website "Company only"
        nvarchar Description "Company only"
        nvarchar Headline "JobSeeker only"
        nvarchar Skills "JobSeeker only"
        nvarchar Bio "JobSeeker only"
        nvarchar Department "Admin only"
    }

    Categories {
        int Id PK
        nvarchar Name UK
        nvarchar Slug UK
        nvarchar Description
        nvarchar IconKey
    }

    Jobs {
        int Id PK
        nvarchar Title
        nvarchar Description
        nvarchar Requirements
        nvarchar Location
        nvarchar JobType
        decimal SalaryMin
        decimal SalaryMax
        int CategoryId FK
        nvarchar CompanyId FK
        datetime2 Deadline
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Applications {
        int Id PK
        int JobId FK
        nvarchar JobSeekerId FK
        nvarchar CoverNote
        nvarchar CvFilePath
        nvarchar CvOriginalName
        nvarchar Status
        datetime2 AppliedAt
        datetime2 UpdatedAt
    }

    Roles {
        nvarchar Id PK
        nvarchar Name UK
    }

    UserRoles {
        nvarchar UserId FK
        nvarchar RoleId FK
    }

    Users ||--o{ Jobs : "publishes"
    Users ||--o{ Applications : "submits"
    Jobs ||--o{ Applications : "receives"
    Categories ||--o{ Jobs : "groups"
    Users }o--o{ Roles : "assigned via UserRoles"
```

### 4.1 Referential actions

| Relationship | Delete behaviour | Reason |
|---|---|---|
| `Job.CompanyId → Users` | `Restrict` | A company cannot be deleted while it owns vacancies; admin deactivates accounts instead. |
| `Job.CategoryId → Categories` | `Restrict` | Categories are reference data and must not silently delete jobs. |
| `JobApplication.JobId → Jobs` | `Cascade` | Deleting a vacancy removes its applications. The service deletes CV files first. |
| `JobApplication.JobSeekerId → Users` | `Restrict` | Preserve application history for audit; accounts are deactivated, not deleted. |

### 4.2 Indexes and constraints

| Index / constraint | Purpose |
|---|---|
| Unique `Users.Email` | Prevents duplicate accounts. |
| Index `Users.IsActive` | Fast filtering of deactivated accounts in the admin area. |
| Unique `Categories.Name`, `Categories.Slug` | Stable category identity for filters and URLs. |
| Composite `Jobs(IsActive, Deadline)` | Public listing and "open job" counts. |
| `Jobs(CategoryId)`, `Jobs(CompanyId)`, `Jobs(Location)` | Filter queries and company dashboards. |
| Unique `Applications(JobId, JobSeekerId)` | Database-level guarantee of one application per seeker per vacancy. |
| `Applications(JobSeekerId)`, `Applications(Status)` | Application history and status counts. |

The combination of the application-level pre-check and the unique index covers two different
problems: the pre-check gives a friendly message for an ordinary duplicate, while the index stops
a double-submit race. If `DbUpdateException` is thrown, the service deletes the file it just saved
and returns the same friendly message.

---

## 5. Use cases

```mermaid
flowchart LR
    Visitor(["Visitor"])
    Seeker(["Job Seeker"])
    Company(["Company"])
    Admin(["Administrator"])

    subgraph Portal["Elevate Workforce Solutions"]
        U1(["Browse home, about and contact"])
        U2(["Browse and search jobs"])
        U3(["View job details"])
        U4(["Register as seeker or company"])
        U5(["Sign in / sign out"])
        U6(["Apply with cover note and PDF CV"])
        U7(["Track and withdraw applications"])
        U8(["Manage own vacancies"])
        U9(["Review applicants and update status"])
        U10(["Manage users"])
        U11(["Moderate all vacancies"])
    end

    Visitor --> U1
    Visitor --> U2
    Visitor --> U3
    Visitor --> U4
    Visitor --> U5

    Seeker --> U5
    Seeker --> U6
    Seeker --> U7

    Company --> U5
    Company --> U8
    Company --> U9

    Admin --> U5
    Admin --> U10
    Admin --> U11
```

### 5.1 Use-case summaries

| Use case | Actor | Precondition | Main flow | Postcondition / rule |
|---|---|---|---|---|
| Register | Visitor | Email unused | Submit details, Identity validates password, account created, role assigned | Seeker or company account ready; unique email enforced |
| Sign in | Any | Active account | Email + password checked with lockout on failure | Cookie issued; dashboard chosen by subtype |
| Browse jobs | Visitor | — | Paged list, filters by keyword, category, location, type | Only open jobs; 10 per page |
| View details | Visitor | Job exists | Company, salary, description, similar roles | Closed/expired jobs show no apply button |
| Apply | Job seeker | Signed in, job open, not already applied | Cover note + PDF validated and stored | One application per seeker per job; Pending status |
| Withdraw | Job seeker | Owns application, not accepted | Status set to Withdrawn | Further status changes blocked |
| Manage vacancies | Company | Signed in as company | Create/edit/close/delete own jobs | Ownership re-checked in service layer |
| Review applicants | Company | Owns the vacancy | List, read cover note, download CV, change status | Cannot see another company's applicants |
| Manage users | Admin | Signed in as admin | Search/filter, activate/deactivate | Cannot deactivate self or the last active admin |
| Moderate jobs | Admin | Signed in as admin | Search, close/reopen/delete any job | Deleting removes applications and CV files |

---

## 6. Interaction design (sequence diagrams)

### 6.1 Job seeker applies for a vacancy

```mermaid
sequenceDiagram
    autonumber
    actor S as Job Seeker
    participant C as ApplicationsController
    participant J as JobService
    participant A as ApplicationService
    participant R as Repositories
    participant F as LocalFileStorage
    participant DB as SQL Server

    S->>C: GET /Applications/Apply/5
    C->>J: GetDetailsAsync(5)
    J-->>C: Job
    C->>A: GetByJobAndSeekerAsync(5, seekerId)
    A-->>C: null (no previous application)
    C-->>S: Apply form

    S->>C: POST /Applications/Apply (cover note + CV)
    C->>C: ModelState.IsValid + anti-forgery
    C->>A: ApplyAsync(5, seeker, note, cv)
    A->>R: GetByIdAsync(5)
    R-->>A: Job
    A->>A: job.IsOpen?
    A->>R: GetByJobAndSeekerAsync(5, seekerId)
    R-->>A: null
    A->>F: SavePdfAsync(cv)
    F->>F: size ≤ 2 MB, .pdf, application/pdf, %PDF- signature
    F-->>A: StoredFile("cvs/{guid}.pdf", "cv.pdf")
    A->>R: AddAsync(application)
    R->>DB: INSERT Applications
    A-->>C: ApplicationResult.Ok
    C-->>S: 302 → /Applications/MyApplications
```

If the job is closed, the seeker already applied, or the file fails validation, the service returns
`ApplicationResult.Failed(message)` and no file or row is kept.

### 6.2 Company changes an application status

```mermaid
sequenceDiagram
    autonumber
    actor C as Company
    participant AC as ApplicationsController
    participant AS as ApplicationService
    participant R as ApplicationRepository
    participant D as JobApplication

    C->>AC: POST /Applications/UpdateStatus (id, Shortlisted)
    AC->>AC: [Authorize(Roles = Company)] + anti-forgery
    AC->>AS: UpdateStatusAsync(id, company, Shortlisted)
    AS->>AS: Enum.IsDefined && status != Withdrawn
    AS->>R: GetByIdAsync(id)
    R-->>AS: Application with Job
    AS->>AS: company.CanManage(application.Job)
    alt company does not own the job
        AS-->>AC: false
        AC-->>C: Flash "status could not be updated" + 302
    else owner
        AS->>D: ChangeStatus(Shortlisted)
        D-->>AS: Status + UpdatedAt changed
        AS->>R: UpdateAsync(application)
        AS-->>AC: true
        AC-->>C: Flash "Application status updated" + 302
    end
```

### 6.3 Administrator deactivates an account

```mermaid
sequenceDiagram
    autonumber
    actor A as Administrator
    participant AC as AdminController
    participant UM as UserManager
    participant DB as SQL Server

    A->>AC: POST /Admin/ToggleUser (id)
    AC->>AC: [Authorize(Roles = Admin)] + anti-forgery
    AC->>UM: FindByIdAsync(id)
    UM-->>AC: User
    alt target is the current administrator
        AC-->>A: Error "cannot deactivate your own account"
    else target is an active admin and only one remains
        AC->>UM: Count active admins
        AC-->>A: Error "at least one active administrator must remain"
    else allowed
        AC->>UM: user.IsActive = !user.IsActive; UpdateAsync(user)
        UM->>DB: UPDATE Users
        AC-->>A: Flash result + 302 to user list
    end
```

`AppUserClaimsPrincipalFactory` and cookie validation reject a deactivated user on the next
request, so deactivation takes effect even if the user still holds a valid cookie.

### 6.4 CV download authorisation

```mermaid
flowchart TD
    Start([GET /Applications/DownloadCv/id]) --> Load[Load application]
    Load --> Found{Application exists?}
    Found -- No --> N404[404 Not Found]
    Found -- Yes --> Who{Current user type}
    Who -- Admin --> Allow
    Who -- Company --> Own{company.CanManage application.Job}
    Who -- JobSeeker --> Mine{application.JobSeekerId == seeker.Id}
    Who -- Other --> N403[403 Forbidden]
    Own -- No --> N403
    Own -- Yes --> Allow
    Mine -- No --> N403
    Mine -- Yes --> Allow
    Allow --> HasCv{CV recorded and file exists?}
    HasCv -- No --> N404
    HasCv -- Yes --> Send[PhysicalFile application/pdf<br/>original file name]
```

CVs are stored in `App_Data/cvs`, outside `wwwroot`, so this authorised action is the only route to
the bytes.

---

## 7. State models

### 7.1 Application status

```mermaid
stateDiagram-v2
    [*] --> Pending : seeker applies
    Pending --> UnderReview : company
    Pending --> Shortlisted : company
    Pending --> Accepted : company
    Pending --> Rejected : company
    Pending --> Withdrawn : seeker
    UnderReview --> Shortlisted : company
    UnderReview --> Accepted : company
    UnderReview --> Rejected : company
    UnderReview --> Withdrawn : seeker
    Shortlisted --> Accepted : company
    Shortlisted --> Rejected : company
    Shortlisted --> Withdrawn : seeker
    Accepted --> [*]
    Rejected --> [*]
    Withdrawn --> [*]

    note right of Accepted
        Withdraw() throws: an accepted offer
        must not disappear from history
    end note
```

Rules enforced in code:

- `ChangeStatus` cannot set `Withdrawn`; only `Withdraw()` may.
- A withdrawn application cannot change status again.
- An accepted application cannot be withdrawn.
- Companies can only use the five statuses shown in `AllowedStatuses`; `Withdrawn` is seeker-only.

### 7.2 Vacancy lifecycle

| State | `IsActive` | Deadline | Visible publicly | Accepts applications |
|---|---|---|---|---|
| Draft / closed | `false` | future | No | No |
| Open | `true` | today or later | Yes | Yes |
| Expired | `true` or `false` | past | No | No |

`Job.Close()` sets `IsActive = false`. `Job.Reopen()` throws if the deadline has passed, because
reopening an expired vacancy without a new deadline would make it permanently unapplyable. An edit
that sets a future deadline can reactivate it through `UpdateAsync`.

---

## 8. Security design

| Threat | Control | Where |
|---|---|---|
| Password theft | Identity hashing, 8+ chars with upper/lower/digit/symbol, no plain-text storage | `Program.cs`, `AccountController` |
| Brute force | Lockout after five failures for ten minutes | `Program.cs` |
| Account enumeration | Same "Invalid email or password" message for unknown, wrong password and inactive accounts | `AccountController.Login` |
| CSRF | `[ValidateAntiForgeryToken]` on every POST; forms use the tag helper | Controllers and views |
| Broken access control | `[Authorize(Roles = ...)]` plus service-layer ownership checks | `Jobs`, `Applications`, `Admin`, `Dashboard` controllers |
| Insecure direct object reference | `company.CanManage(job)` before edit/delete/applicant list; `seeker.Owns(application)` before withdraw | `JobService`, `ApplicationService` |
| Malicious upload | Extension, MIME type, size (≤ 2 MB) and `%PDF-` signature checked; random stored name | `LocalFileStorage` |
| CV exposure | Stored outside `wwwroot`; download only through `DownloadCv` with a role/ownership check | `LocalFileStorage`, `ApplicationsController` |
| Stored XSS in descriptions | Descriptions are rendered as safe encoded text with a constrained rich-text helper, not raw HTML | `Helpers/TextContent.cs`, views |
| CSRF on logout | Logout is POST-only | `AccountController.Logout` |
| Deactivated user keeps access | `IsActive` checked at login and again in cookie validation | `Program.cs`, `AccountController` |
| Over-posting | Dedicated view models; company and seeker IDs come from the signed-in principal, never the form | `JobFormViewModel`, `ApplyJobViewModel` |
| Self-lockout | Admin cannot deactivate self or the last active administrator | `AdminController.ToggleUser` |
| Path traversal | `GetPhysicalPath` canonicalises and confirms the path stays under `App_Data` | `LocalFileStorage` |

Additional hardening already present: HTTPS redirection, HSTS outside development, secure
`HttpOnly` Identity cookie, and a generic error page that does not leak stack traces.

---

## 9. Validation and error handling

Validation happens in three layers:

1. **Client hints** — HTML5 `required`, `type="date"`, `accept="application/pdf"`, `maxlength`.
2. **Server-side model validation** — data annotations and `IValidatableObject` on view models
   (deadline not in the past, minimum salary ≤ maximum salary, description ≥ 30 characters).
3. **Business validation** — service and domain rules (open vacancy, duplicate application, file
   signature, ownership, status transition).

Expected failures are returned as values (`ApplicationResult`, `bool`) and shown through
`TempData` flash messages or `ModelState` errors. Unexpected failures are logged by the framework
and routed to `Views/Shared/Error.cshtml`. A friendly status-code page handles 404 and 403.

---

## 10. Design patterns used

| Pattern | Where | Why |
|---|---|---|
| MVC | Whole application | Required architecture; clear separation of input, logic and presentation. |
| Repository | `Data/Repositories` | Isolates EF Core and makes services testable. |
| Service layer | `Services` | Central place for use cases and ownership rules. |
| Dependency injection | `Program.cs` | Loose coupling; interfaces resolved per request. |
| Strategy-like abstraction | `IFileStorage` | Real local storage in production, fake in tests. |
| Template method / inheritance | `User` hierarchy | Shared account state with specialised behaviour. |
| Factory method | `PaginatedList<T>.CreateAsync` | Builds a page plus metadata in one place. |
| Result object | `ApplicationResult` | Expected failures without exceptions. |
| View model / DTO | `Models/ViewModels` | Prevents over-posting and shapes data for Razor. |
| Value object (record) | `PortalStats`, `StoredFile`, `CategoryStat` | Immutable, intention-revealing data. |
| Guard clauses | Domain methods | Fail fast on invalid transitions. |

---

## 11. Testing strategy

Tests live in `JobSeeker_Suyal.Tests` and run with `dotnet test`. Every test gets a fresh EF Core
InMemory database (unique name) and, where needed, a `FakeFileStorage` that records saved and
deleted paths. This means the suite never touches LocalDB or the real `App_Data` folder.

| Test class | Count | Coverage |
|---|---|---|
| `DomainRulesTests` | 8 | `IsOpen` (today, expired, closed), `Reopen` guard, `CanManage`, polymorphic `GetDisplayName`, withdraw-accepted guard, status-change-after-withdrawal guard |
| `JobServiceTests` | 8 | 12 open jobs → 10 + 2 pagination, out-of-range page clamp, title/category/location/type filters, create ownership and trimming, update denied for another company, update allowed for owner, delete denied for another company, delete removes CV files |
| `ApplicationServiceTests` | 8 | closed job rejected, expired job rejected, cover note + private CV path saved, duplicate rejected, status change denied for another company, status change allowed for owner, withdraw denied for another seeker, applicant list denied for another company |

`dotnet test JobSeeker_Suyal.slnx` currently reports **24 passed, 0 failed**.

Manual smoke checks were also performed against the running application: public pages return 200,
`/Jobs` renders 10 cards on each page (the 48 open vacancies span 5 pages, with 8 on the last page),
the 50 seeded companies, seekers and vacancies appear in the admin screens, seeded accounts sign in,
company-only and seeker-only URLs redirect to the access-denied page for the wrong role, and an
apply page opens only for an open vacancy the seeker has not already applied to.

---

## 12. Requirement traceability

| Requirement | Design element | Primary evidence |
|---|---|---|
| FR1 Registration | `AccountController.RegisterSeeker` / `RegisterCompany`; `JobSeeker`, `Company` entities | `Views/Account/Register.cshtml` |
| FR2 Login | `AccountController.Login`; Identity + lockout | `Views/Account/Login.cshtml` |
| FR3 Logout | POST-only `AccountController.Logout` | `_Layout.cshtml` logout form |
| FR4 Role access | `RoleNames`, `[Authorize(Roles = ...)]`, `BaseController.RedirectToDashboard` | Controllers |
| FR5 Paginated listings | `PaginatedList<T>`, `_Pager`, `PageSize = 10` | `JobsController.Index`, `JobRepository.SearchAsync` |
| FR6 Company job CRUD | `JobService.CreateAsync/UpdateAsync/DeleteAsync`, `Company.CanManage` | `JobsController`, `JobServiceTests` |
| FR7 Apply with cover note + PDF | `ApplicationService.ApplyAsync`, `LocalFileStorage` | `ApplicationsController`, `ApplicationServiceTests` |
| FR8 Company application dashboard | `ApplicationService.GetJobApplicationsAsync`, `DashboardService.GetCompanyDashboardAsync` | `ApplicationsController.ForJob`, `Dashboard/Company` |
| FR9 Search and filter | `JobQuery`, `JobRepository.SearchAsync` | `Jobs/Index` filter bar, `JobServiceTests` |
| FR10 Seeker application history | `GetSeekerApplicationsAsync`, `DashboardService.GetSeekerDashboardAsync` | `Applications/MyApplications`, `Dashboard/Seeker` |
| FR11 Admin user management | `AdminController.Users` / `ToggleUser`, `IsActive` | `Admin/Users` |
| FR12 Admin job management | `AdminController.Jobs` / `ToggleJob` / `DeleteJob` | `Admin/Jobs` |
| FR13 Public pages | `HomeController` Index, About, Contact, Privacy | `Views/Home/*` |

---

## 13. Configuration and deployment notes

- **Connection string:** `Server=(localdb)\MSSQLLocalDB;Database=JobSeekerSuyalDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
- **Startup:** `Program.cs` applies pending migrations and calls `DbSeeder` inside a scope. Seeding
  is idempotent: it ensures the roles and categories, the named demo accounts, and then tops the
  generated companies, job seekers and vacancies up to fifty each. Sample applications are only
  inserted when the application table is empty.
- **CV folder:** `App_Data/cvs` is created on demand. It is deliberately outside `wwwroot` and
  should be excluded from any published archive; the seeder regenerates sample CVs.
- **Logging:** contact enquiries and registration events are written through `ILogger`; database
  commands are logged at `Information` in development and suppressed for ASP.NET Core at
  `Warning`.
- **Scaling path:** because services sit behind interfaces, the same rules can be exposed by a Web
  API, and `IFileStorage` can be swapped for blob storage without touching controllers.

---

## 14. Known limitations

- The contact form logs the enquiry instead of sending email, to keep the assignment
  self-contained.
- Search is `Contains`-based and case-insensitive through SQL Server collation; a production
  system would use full-text search.
- There is no password-reset or email-confirmation flow; accounts are marked confirmed at
  registration for the demo.
- The seeded PDF CVs are minimal valid PDF documents generated at startup, not real résumés.
