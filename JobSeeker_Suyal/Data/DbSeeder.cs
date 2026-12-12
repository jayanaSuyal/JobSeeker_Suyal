using System.Text;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Data;

/// <summary>
/// Creates the demo database content used by the application and by the test plan:
/// roles, an administrator, fifty companies, fifty job seekers, ten categories,
/// fifty vacancies and a set of applications in different states.
/// </summary>
public static class DbSeeder
{
    private const int TargetCompanyCount = 50;
    private const int TargetJobSeekerCount = 50;
    private const int TargetJobCount = 50;

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var environment = services.GetRequiredService<IWebHostEnvironment>();

        foreach (var role in new[] { RoleNames.Admin, RoleNames.Company, RoleNames.JobSeeker })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role {role}: {string.Join("; ", roleResult.Errors.Select(e => e.Description))}");
                }
            }
        }

        var admin = await EnsureUserAsync(
            userManager,
            new Admin
            {
                FullName = "Elevate Administrator",
                Department = "Operations",
                CreatedAt = DateTime.UtcNow.AddMonths(-3)
            },
            "admin@elevate.test",
            "Admin@123",
            RoleNames.Admin);

        var companyA = await EnsureUserAsync(
            userManager,
            new Company
            {
                FullName = "Niraj Shrestha",
                CompanyName = "TechNepal Solutions",
                Location = "Kathmandu",
                Website = "https://technepal.example.com",
                Description = "A Kathmandu-based product studio building software for financial services, logistics and public-sector clients across Nepal and South Asia.",
                CreatedAt = DateTime.UtcNow.AddMonths(-5)
            },
            "companya@test.com",
            "Company@123",
            RoleNames.Company);

        var companyB = await EnsureUserAsync(
            userManager,
            new Company
            {
                FullName = "Anisha Thapa",
                CompanyName = "Himalayan Hospitality Group",
                Location = "Pokhara",
                Website = "https://himalayanhospitality.example.com",
                Description = "A family-run hospitality group operating boutique hotels, lakeside resorts and event venues in Pokhara and the Annapurna region.",
                CreatedAt = DateTime.UtcNow.AddMonths(-4)
            },
            "companyb@test.com",
            "Company@123",
            RoleNames.Company);

        var seeker1 = await EnsureUserAsync(
            userManager,
            new JobSeeker
            {
                FullName = "Aarav Sharma",
                Headline = "Full-stack developer with 4 years' experience",
                Skills = "C#, ASP.NET Core, JavaScript, SQL Server, Azure",
                Bio = "I build reliable web applications and enjoy working closely with designers and operations teams.",
                CreatedAt = DateTime.UtcNow.AddMonths(-2)
            },
            "seeker1@test.com",
            "Seeker@123",
            RoleNames.JobSeeker);

        var seeker2 = await EnsureUserAsync(
            userManager,
            new JobSeeker
            {
                FullName = "Priya Gurung",
                Headline = "Customer experience specialist moving into product",
                Skills = "Customer support, communication, CRM, data analysis",
                Bio = "Five years supporting customers in travel and hospitality, now looking for a product-focused role.",
                CreatedAt = DateTime.UtcNow.AddMonths(-1)
            },
            "seeker2@test.com",
            "Seeker@123",
            RoleNames.JobSeeker);

        await EnsureGeneratedCompaniesAsync(userManager);
        await EnsureGeneratedSeekersAsync(userManager);

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { Name = "IT & Software", Slug = "it-software", IconKey = "code", Description = "Engineering, data, product and support roles in technology." },
                new Category { Name = "Design", Slug = "design", IconKey = "design", Description = "Product, visual and user-experience design." },
                new Category { Name = "Sales & Marketing", Slug = "sales-marketing", IconKey = "megaphone", Description = "Growth, brand, content and business development." },
                new Category { Name = "Customer Service", Slug = "customer-service", IconKey = "support", Description = "Customer success, support and service delivery." },
                new Category { Name = "Hospitality", Slug = "hospitality", IconKey = "hotel", Description = "Hotels, travel, food and guest experience." },
                new Category { Name = "Accounting & Finance", Slug = "accounting-finance", IconKey = "chart", Description = "Accounts, audit, banking and financial analysis." },
                new Category { Name = "Engineering", Slug = "engineering", IconKey = "gear", Description = "Civil, electrical, mechanical and site engineering." },
                new Category { Name = "Healthcare", Slug = "healthcare", IconKey = "health", Description = "Clinical, nursing, pharmacy and public health roles." },
                new Category { Name = "Education", Slug = "education", IconKey = "book", Description = "Teaching, training and academic administration." },
                new Category { Name = "Administration", Slug = "administration", IconKey = "briefcase", Description = "Office management, HR and operations support." });

            await context.SaveChangesAsync();
        }

        if (!await context.Jobs.AnyAsync())
        {
            var categories = await context.Categories.ToDictionaryAsync(c => c.Slug);

            var jobs = new List<Job>
            {
                BuildJob(companyA, categories["it-software"], "Senior .NET Developer", JobType.FullTime, "Kathmandu", 120000, 180000, 20, 1, true,
                    """
                    We are looking for a senior .NET developer to lead the design and delivery of secure web applications for our financial-services clients.

                    You will work in a small cross-functional team, review code, shape technical decisions and mentor two junior developers. Our stack is ASP.NET Core, Entity Framework Core, SQL Server and Azure.

                    This is a hybrid role with three days a week in our Lazimpat office.
                    """,
                    """
                    - 4+ years building production applications with C# and ASP.NET Core
                    - Strong SQL Server and Entity Framework Core knowledge
                    - Experience with automated testing and Git-based workflows
                    - Clear written and spoken English
                    - Bonus: Azure certification or fintech experience
                    """),
                BuildJob(companyA, categories["it-software"], "Frontend Engineer (React)", JobType.FullTime, "Lalitpur", 90000, 140000, 14, 2, true,
                    """
                    Join our product team to build accessible, fast interfaces for a platform used by thousands of people every day.

                    You will pair with designers, turn Figma files into reusable components and improve performance across the application. We care about clean code, sensible state management and real user feedback.
                    """,
                    """
                    - 2+ years with React, TypeScript and modern CSS
                    - Experience with responsive design and accessibility
                    - Comfortable using Git and code review
                    - Bonus: design-system or Next.js experience
                    """),
                BuildJob(companyA, categories["it-software"], "Junior QA Engineer", JobType.FullTime, "Kathmandu", 45000, 65000, 10, 3, true,
                    """
                    Start your testing career in a team that treats quality as everyone's job. You will write test cases, explore new features, log clear defects and help automate regression checks.

                    We provide a structured three-month onboarding plan and pay for one professional certification in your first year.
                    """,
                    """
                    - Understanding of software testing fundamentals
                    - Careful attention to detail and clear writing
                    - Basic SQL and API testing knowledge
                    - Bonus: experience with Playwright, Selenium or Postman
                    """),
                BuildJob(companyA, categories["design"], "Product Designer (UI/UX)", JobType.Contract, "Remote", 70000, 110000, 25, 4, true,
                    """
                    We need a product designer for a six-month contract on a new public-service platform.

                    You will run discovery interviews, map user journeys, produce wireframes and work with engineers to ship polished, accessible screens. The team meets online twice a week, so you can work from anywhere in Nepal.
                    """,
                    """
                    - Portfolio showing end-to-end product design work
                    - Confident with Figma and user research methods
                    - Able to explain design decisions to non-designers
                    - Experience designing accessible interfaces is an advantage
                    """),
                BuildJob(companyA, categories["it-software"], "DevOps Engineer", JobType.FullTime, "Kathmandu", 130000, 190000, 18, 5, true,
                    """
                    Help us make deployments boring. You will maintain our Azure infrastructure, improve CI/CD pipelines, monitor production systems and work with developers to reduce operational risk.

                    Our team values automation, clear documentation and calm incident response over heroics.
                    """,
                    """
                    - Experience with Azure or AWS infrastructure
                    - Strong Linux, Docker and CI/CD skills
                    - Practical knowledge of monitoring and logging
                    - Bonus: Terraform, Kubernetes or security certification
                    """),
                BuildJob(companyA, categories["it-software"], "Data Analyst", JobType.FullTime, "Lalitpur", 75000, 105000, 7, 6, true,
                    """
                    Turn operational data into decisions. You will build dashboards, answer business questions, check data quality and present findings to non-technical colleagues.

                    This role suits someone who enjoys both careful analysis and clear storytelling.
                    """,
                    """
                    - Strong SQL and spreadsheet skills
                    - Experience with Power BI, Tableau or a similar tool
                    - Basic Python or R for analysis
                    - Able to explain findings simply and honestly
                    """),
                BuildJob(companyA, categories["it-software"], "Mobile Developer (Flutter)", JobType.FullTime, "Pokhara", 80000, 120000, 21, 7, true,
                    """
                    Build a new mobile experience for our logistics customers. You will own features from API integration through release, working with a backend developer and a designer.

                    We support remote work, but the team meets in Pokhara once a month.
                    """,
                    """
                    - 2+ years building Flutter applications
                    - Experience publishing apps to the Play Store or App Store
                    - Comfortable consuming REST APIs
                    - Good understanding of offline-first data
                    """),
                BuildJob(companyA, categories["sales-marketing"], "Digital Marketing Officer", JobType.FullTime, "Kathmandu", 40000, 60000, 12, 8, true,
                    """
                    Plan and run campaigns that help more people discover our products. You will manage social channels, write clear copy, report on performance and test new ideas with a small budget.

                    You will report to the growth lead and work closely with the design and product teams.
                    """,
                    """
                    - 1-2 years in digital marketing
                    - Experience with Meta Ads and Google Analytics
                    - Strong writing and editing skills
                    - Bonus: SEO or email-marketing experience
                    """),
                BuildJob(companyA, categories["customer-service"], "Customer Success Associate", JobType.FullTime, "Kathmandu", 35000, 50000, 9, 9, true,
                    """
                    Be the first friendly voice our customers hear. You will answer questions, solve problems, document recurring issues and share feedback with the product team.

                    The role is office-based for the first three months, with a hybrid pattern afterwards.
                    """,
                    """
                    - Excellent Nepali and English communication
                    - Patience and a genuine wish to help people
                    - Comfortable learning new software
                    - Experience in a support role is an advantage
                    """),
                BuildJob(companyA, categories["it-software"], "IT Support Technician", JobType.FullTime, "Bhaktapur", 30000, 45000, 5, 10, true,
                    """
                    Support our growing office network and help colleagues work without interruption. You will set up laptops, manage user accounts, troubleshoot hardware and keep an asset register.

                    This is a great first role for someone who enjoys solving practical problems.
                    """,
                    """
                    - Basic Windows, networking and hardware knowledge
                    - Clear communication and a helpful manner
                    - Willingness to learn Microsoft 365 administration
                    - Bonus: a relevant certificate or diploma
                    """),
                BuildJob(companyA, categories["it-software"], "Backend Developer (Node.js)", JobType.FullTime, "Kathmandu", 85000, 125000, 30, 11, false,
                    """
                    This role has been filled. It remains in the system as a closed vacancy so that the company can keep its application history.

                    We build APIs for a logistics platform using Node.js, PostgreSQL and Redis.
                    """,
                    """
                    - 3+ years with Node.js
                    - Experience designing REST APIs
                    - Comfortable with PostgreSQL
                    """),
                BuildJob(companyA, categories["it-software"], "Product Manager", JobType.FullTime, "Kathmandu", 150000, 220000, -3, 12, true,
                    """
                    This vacancy has passed its deadline and is kept for record-keeping. It demonstrates that the public list hides expired jobs even when their active flag is still on.
                    """,
                    """
                    - 4+ years in product management
                    - Experience with discovery and delivery
                    """),
                BuildJob(companyB, categories["hospitality"], "Hotel Operations Manager", JobType.FullTime, "Pokhara", 70000, 100000, 16, 1, true,
                    """
                    Lead the day-to-day operation of our 42-room lakeside hotel. You will manage front office, housekeeping and food-and-beverage teams, keep service standards high and control costs without cutting corners on guest care.

                    The role reports to the group director and includes performance-based accommodation benefits.
                    """,
                    """
                    - 5+ years in hotel operations, including team leadership
                    - Strong understanding of guest service and revenue management
                    - Calm problem-solving during busy periods
                    - Degree or diploma in hospitality management preferred
                    """),
                BuildJob(companyB, categories["hospitality"], "Front Desk Executive", JobType.FullTime, "Pokhara", 30000, 40000, 11, 2, true,
                    """
                    Be the welcoming face of our boutique hotel. You will manage check-in and check-out, answer guest questions, handle reservations and coordinate with housekeeping and the kitchen.

                    Shifts rotate between morning and afternoon, with two days off each week.
                    """,
                    """
                    - Excellent Nepali and English communication
                    - Comfortable with booking software and basic Excel
                    - Friendly, organised and reliable
                    - Previous hotel experience is an advantage
                    """)
            };

            context.Jobs.AddRange(jobs);
            await context.SaveChangesAsync();
        }

        if (!await context.Applications.AnyAsync())
        {
            EnsureSampleCv(environment);

            // Generated vacancies can reuse a curated title, so restrict this lookup to the
            // two curated demo companies. The sample applications only target those jobs.
            var jobs = await context.Jobs
                .Where(j => j.CompanyId == companyA.Id || j.CompanyId == companyB.Id)
                .ToDictionaryAsync(j => j.Title);
            var sampleCv = "cvs/seed-cv.pdf";

            context.Applications.AddRange(
                NewApplication(jobs["Senior .NET Developer"], seeker1, ApplicationStatus.Shortlisted, 4,
                    "I have spent the last three years building ASP.NET Core services and would welcome the chance to work on your financial-services platform. I am comfortable leading code reviews and mentoring junior developers.", sampleCv, "aarav-sharma-cv.pdf"),
                NewApplication(jobs["Junior QA Engineer"], seeker1, ApplicationStatus.UnderReview, 3,
                    "I am moving from development into quality engineering and have been practising API testing with Postman. I would bring a developer's understanding of how defects happen.", sampleCv, "aarav-sharma-cv.pdf"),
                NewApplication(jobs["Data Analyst"], seeker1, ApplicationStatus.Pending, 2,
                    "I enjoy turning messy operational data into clear dashboards and have used SQL Server and Power BI in my current role.", sampleCv, "aarav-sharma-cv.pdf"),
                NewApplication(jobs["Hotel Operations Manager"], seeker1, ApplicationStatus.Pending, 1,
                    "Although my background is in technology, I have run operations for a small hospitality business and would like to discuss how my process skills transfer.", sampleCv, "aarav-sharma-cv.pdf"),
                NewApplication(jobs["DevOps Engineer"], seeker1, ApplicationStatus.Withdrawn, 8,
                    "I am interested in the infrastructure side of the platform and have been learning Azure and Docker.", sampleCv, "aarav-sharma-cv.pdf"),
                NewApplication(jobs["Senior .NET Developer"], seeker2, ApplicationStatus.Rejected, 6,
                    "I am keen to move into engineering after five years in customer-facing roles and have completed a C# fundamentals course.", sampleCv, "priya-gurung-cv.pdf"),
                NewApplication(jobs["Frontend Engineer (React)"], seeker2, ApplicationStatus.Pending, 2,
                    "I have been building small React projects and would love to grow in a team with strong design and code-review practices.", sampleCv, "priya-gurung-cv.pdf"),
                NewApplication(jobs["Customer Success Associate"], seeker2, ApplicationStatus.Accepted, 9,
                    "Customer success is where I have done my best work. I enjoy solving problems, documenting recurring issues and helping a product team hear the customer's voice.", sampleCv, "priya-gurung-cv.pdf"),
                NewApplication(jobs["Front Desk Executive"], seeker2, ApplicationStatus.UnderReview, 3,
                    "I have five years of hospitality and customer-service experience in Pokhara and would be glad to return to a front-desk role with a group I admire.", sampleCv, "priya-gurung-cv.pdf"),
                NewApplication(jobs["IT Support Technician"], seeker2, ApplicationStatus.Pending, 1,
                    "I am practical with computers, patient with people and looking for a role where I can learn IT administration properly.", sampleCv, "priya-gurung-cv.pdf"));

            await context.SaveChangesAsync();
        }

        // Run the generated-vacancy top-up last so the curated applications above are
        // created before any duplicate generated titles exist.
        await EnsureGeneratedJobsAsync(context);
    }

    private static async Task EnsureGeneratedCompaniesAsync(UserManager<User> userManager)
    {
        var prefixes = new[]
        {
            "Annapurna", "Bagmati", "Gandaki", "Karnali",
            "Koshi", "Lumbini", "Mahakali", "Narayani"
        };
        var industries = new[]
        {
            "Technologies", "Finance", "Traders",
            "Hospitality", "Health Care", "Education"
        };
        var locations = new[]
        {
            "Kathmandu", "Lalitpur", "Bhaktapur", "Pokhara", "Chitwan",
            "Butwal", "Biratnagar", "Dharan", "Nepalgunj", "Hetauda"
        };
        var descriptions = new[]
        {
            "A growing organisation investing in people, systems and long-term customer relationships.",
            "A professional services business serving clients across Nepal with practical, reliable work.",
            "A local employer with a strong focus on service quality, training and internal promotion.",
            "A modern company combining local knowledge with national reach and responsible growth."
        };

        for (var index = 0; index < TargetCompanyCount - 2; index++)
        {
            var prefix = prefixes[index % prefixes.Length];
            var industry = industries[index / prefixes.Length];
            var location = locations[index % locations.Length];
            var description = descriptions[index % descriptions.Length];

            await EnsureUserAsync(
                userManager,
                new Company
                {
                    FullName = "Hiring Manager",
                    CompanyName = $"{prefix} {industry}",
                    Location = location,
                    Website = $"https://{prefix.ToLowerInvariant()}-{industry.Replace(" ", string.Empty).ToLowerInvariant()}.example.com",
                    Description = $"{description} Based in {location}.",
                    CreatedAt = DateTime.UtcNow.AddDays(-(index + 5))
                },
                $"company{index + 3:00}@test.com",
                "Company@123",
                RoleNames.Company);
        }
    }

    private static async Task EnsureGeneratedSeekersAsync(UserManager<User> userManager)
    {
        var firstNames = new[]
        {
            "Sita", "Rohan", "Maya", "Kiran", "Anisha", "Bikash",
            "Nisha", "Sandesh", "Puja", "Dipak", "Sabina", "Ramesh"
        };
        var lastNames = new[] { "Shrestha", "Gurung", "Thapa", "Karki" };
        var headlines = new[]
        {
            "Frontend developer focused on accessible interfaces",
            "Data analyst turning operational data into decisions",
            "Customer service professional moving into operations",
            "Marketing graduate with a strong writing portfolio",
            "Finance student preparing for professional qualifications",
            "Engineering technician with site and project experience"
        };
        var skills = new[]
        {
            "JavaScript, React, CSS, accessibility",
            "SQL, Excel, Power BI, data quality",
            "Customer support, CRM, communication, documentation",
            "Digital marketing, content writing, analytics",
            "Accounting, reconciliation, Excel, attention to detail",
            "AutoCAD, site supervision, safety, project coordination"
        };
        var cities = new[]
        {
            "Kathmandu", "Lalitpur", "Pokhara", "Chitwan", "Butwal", "Biratnagar"
        };

        for (var index = 0; index < TargetJobSeekerCount - 2; index++)
        {
            var firstName = firstNames[index % firstNames.Length];
            var lastName = lastNames[index / firstNames.Length];
            var headline = headlines[index % headlines.Length];
            var skill = skills[index % skills.Length];
            var city = cities[index % cities.Length];

            await EnsureUserAsync(
                userManager,
                new JobSeeker
                {
                    FullName = $"{firstName} {lastName}",
                    Headline = headline,
                    Skills = skill,
                    Bio = $"{headline}. Based in {city} and open to opportunities across Nepal.",
                    CreatedAt = DateTime.UtcNow.AddDays(-(index + 3))
                },
                $"seeker{index + 3:00}@test.com",
                "Seeker@123",
                RoleNames.JobSeeker);
        }
    }

    /// <summary>
    /// Tops the vacancy table up to fifty rows. The curated demo vacancies are created
    /// first, so this only adds the extra volume needed for pagination and admin testing.
    /// </summary>
    private static async Task EnsureGeneratedJobsAsync(AppDbContext context)
    {
        var existingCount = await context.Jobs.CountAsync();
        if (existingCount >= TargetJobCount)
        {
            return;
        }

        var categories = await context.Categories.ToDictionaryAsync(c => c.Slug);
        var companies = await context.Users
            .OfType<Company>()
            .OrderBy(c => c.Email)
            .ToListAsync();

        if (companies.Count == 0 || categories.Count == 0)
        {
            return;
        }

        var roles = new (string Title, string CategorySlug, JobType Type)[]
        {
            ("Software Engineer", "it-software", JobType.FullTime),
            ("Frontend Developer", "it-software", JobType.FullTime),
            ("Data Engineer", "it-software", JobType.FullTime),
            ("QA Analyst", "it-software", JobType.FullTime),
            ("Product Designer", "design", JobType.Contract),
            ("Graphic Designer", "design", JobType.PartTime),
            ("Marketing Executive", "sales-marketing", JobType.FullTime),
            ("Sales Representative", "sales-marketing", JobType.FullTime),
            ("Customer Support Officer", "customer-service", JobType.FullTime),
            ("Guest Relations Officer", "hospitality", JobType.FullTime),
            ("Accountant", "accounting-finance", JobType.FullTime),
            ("Financial Analyst", "accounting-finance", JobType.FullTime),
            ("Civil Engineer", "engineering", JobType.FullTime),
            ("Electrical Engineer", "engineering", JobType.FullTime),
            ("Staff Nurse", "healthcare", JobType.FullTime),
            ("Pharmacy Assistant", "healthcare", JobType.PartTime),
            ("Secondary Teacher", "education", JobType.FullTime),
            ("Training Coordinator", "education", JobType.Contract),
            ("HR Officer", "administration", JobType.FullTime),
            ("Office Administrator", "administration", JobType.PartTime),
            ("DevOps Engineer", "it-software", JobType.FullTime),
            ("Business Analyst", "it-software", JobType.FullTime),
            ("Content Writer", "sales-marketing", JobType.Remote),
            ("Call Centre Agent", "customer-service", JobType.FullTime),
            ("Hotel Duty Manager", "hospitality", JobType.FullTime),
            ("Audit Associate", "accounting-finance", JobType.FullTime),
            ("Mechanical Engineer", "engineering", JobType.FullTime),
            ("Lab Technician", "healthcare", JobType.FullTime),
            ("Primary Teacher", "education", JobType.FullTime),
            ("Receptionist", "administration", JobType.FullTime),
            ("Mobile Developer", "it-software", JobType.FullTime),
            ("UX Researcher", "design", JobType.Contract),
            ("SEO Specialist", "sales-marketing", JobType.Remote),
            ("Operations Coordinator", "administration", JobType.FullTime),
            ("Site Supervisor", "engineering", JobType.FullTime),
            ("Physiotherapist", "healthcare", JobType.PartTime)
        };

        var locations = new[]
        {
            "Kathmandu", "Lalitpur", "Bhaktapur", "Pokhara", "Chitwan",
            "Butwal", "Biratnagar", "Dharan", "Nepalgunj", "Hetauda"
        };

        var jobs = new List<Job>(TargetJobCount - existingCount);

        for (var index = 0; index < TargetJobCount - existingCount; index++)
        {
            var role = roles[index % roles.Length];
            var company = companies[index % companies.Count];
            var location = locations[index % locations.Length];
            var salaryMin = 35_000 + (index % 12) * 5_000;
            var salaryMax = salaryMin + 20_000 + (index % 6) * 5_000;

            jobs.Add(BuildJob(
                company,
                categories[role.CategorySlug],
                role.Title,
                role.Type,
                location,
                salaryMin,
                salaryMax,
                10 + index % 30,
                index + 1,
                true,
                $"""
                {company.CompanyName} is hiring a {role.Title} to join our team in {location}.

                You will work with experienced colleagues, take ownership of your work and contribute to services used by customers across Nepal. We offer a supportive environment, clear priorities and room to grow.
                """,
                """
                - Relevant experience or a strong portfolio for the role
                - Good communication and teamwork skills
                - Willingness to learn and take feedback
                - Attention to detail and reliable time management
                """));
        }

        context.Jobs.AddRange(jobs);
        await context.SaveChangesAsync();
    }

    private static Job BuildJob(
        Company company,
        Category category,
        string title,
        JobType jobType,
        string location,
        decimal salaryMin,
        decimal salaryMax,
        int deadlineDaysFromToday,
        int createdDaysAgo,
        bool isActive,
        string description,
        string requirements)
    {
        var createdAt = DateTime.UtcNow.AddDays(-createdDaysAgo);
        return new Job
        {
            Title = title,
            Description = description,
            Requirements = requirements,
            Location = location,
            JobType = jobType,
            SalaryMin = salaryMin,
            SalaryMax = salaryMax,
            CategoryId = category.Id,
            CompanyId = company.Id,
            Deadline = DateTime.UtcNow.Date.AddDays(deadlineDaysFromToday),
            IsActive = isActive,
            CreatedAt = createdAt,
            UpdatedAt = createdAt
        };
    }

    private static JobApplication NewApplication(
        Job job,
        JobSeeker seeker,
        ApplicationStatus status,
        int daysAgo,
        string coverNote,
        string cvPath,
        string cvName)
    {
        var appliedAt = DateTime.UtcNow.AddDays(-daysAgo);
        return new JobApplication
        {
            JobId = job.Id,
            JobSeekerId = seeker.Id,
            CoverNote = coverNote,
            CvFilePath = cvPath,
            CvOriginalName = cvName,
            Status = status,
            AppliedAt = appliedAt,
            UpdatedAt = appliedAt
        };
    }

    private static async Task<T> EnsureUserAsync<T>(
        UserManager<User> userManager,
        T user,
        string email,
        string password,
        string role) where T : User
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            if (existing is not T)
            {
                throw new InvalidOperationException($"{email} already exists with a different account type.");
            }

            if (!await userManager.IsInRoleAsync(existing, role))
            {
                await userManager.AddToRoleAsync(existing, role);
            }

            return (T)existing;
        }

        user.UserName = email;
        user.Email = email;
        user.EmailConfirmed = true;
        user.IsActive = true;

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not create {email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not add {email} to {role}: {string.Join("; ", roleResult.Errors.Select(e => e.Description))}");
        }

        return user;
    }

    private static void EnsureSampleCv(IWebHostEnvironment environment)
    {
        var folder = Path.Combine(environment.ContentRootPath, "App_Data", "cvs");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "seed-cv.pdf");

        if (!File.Exists(path))
        {
            File.WriteAllBytes(path, BuildSamplePdf());
        }
    }

    /// <summary>Builds a tiny but valid one-page PDF for the seeded demo applications.</summary>
    private static byte[] BuildSamplePdf()
    {
        const string content =
            "BT\n" +
            "/F1 18 Tf\n" +
            "72 760 Td\n" +
            "(Sample CV) Tj\n" +
            "0 -28 Td\n" +
            "/F1 11 Tf\n" +
            "(Prepared for the Elevate Workforce Solutions demo.) Tj\n" +
            "0 -22 Td\n" +
            "(Name: Demo Applicant) Tj\n" +
            "0 -18 Td\n" +
            "(Email: demo@elevate.test) Tj\n" +
            "0 -18 Td\n" +
            "(Skills: C#, ASP.NET Core, SQL Server, communication) Tj\n" +
            "0 -28 Td\n" +
            "(This file exists so that the CV download permission flow can be demonstrated.) Tj\n" +
            "ET";

        var objects = new[]
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
            $"<< /Length {Encoding.ASCII.GetByteCount(content)} >>\nstream\n{content}\nendstream"
        };

        var builder = new StringBuilder();
        builder.Append("%PDF-1.4\n");
        var offsets = new List<int>();

        for (var i = 0; i < objects.Length; i++)
        {
            offsets.Add(Encoding.ASCII.GetByteCount(builder.ToString()));
            builder.Append($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }

        var xrefOffset = Encoding.ASCII.GetByteCount(builder.ToString());
        builder.Append("xref\n0 6\n");
        builder.Append("0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            builder.Append($"{offset:D10} 00000 n \n");
        }

        builder.Append("trailer\n<< /Size 6 /Root 1 0 R >>\n");
        builder.Append($"startxref\n{xrefOffset}\n%%EOF\n");

        return Encoding.ASCII.GetBytes(builder.ToString());
    }
}
