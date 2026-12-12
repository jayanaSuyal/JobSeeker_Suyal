# Written Report Checklist: Elevate Workforce Solutions (Unit 22: Application Development)

**Student:** Suyal Jayana | **Assessor:** Sanam Sitoula | **Issued:** 19 Nov 2026 | **Due:** 19 Jan 2027
**Target length:** 10,000 words, **excluding** the front page, contents, table of figures, table of tables and references

Tick each box as you finish it. Work top to bottom: Part A is the rules that apply to everything, Part B is section by section, Part C maps every grading criterion to evidence, and Parts D to F cover the schedule, final checks and submission.

---

## Part A. Rules that apply to the whole report

### Brief requirements (from the assignment brief)
- [ ] Written in your **own words**; plagiarism is unacceptable (Academic Misconduct Policy, sections 3.4.1 and 3.4.2)
- [ ] **Times New Roman, size 12, 1.5 line spacing** for the whole report
- [ ] **Headers and footers**, **headings and subheadings**, and clear paragraphs
- [ ] Illustrated with **screenshots, images, tables, charts and diagrams**
- [ ] **Harvard referencing** in the text and in a reference list at the end
- [ ] Sources are **accepted types only**: research papers (journals, conference papers, theses), textbooks, government data, and websites of a registered organisation, educational institution or government agency
- [ ] No unreliable sources (blogs, forums, news aggregators, AI chat outputs, anonymous websites)
- [ ] Report run through the **plagiarism detection tool** before submission
- [ ] Cover sheet completed and **signed** and attached
- [ ] **Submitted on time.** Late submission removes any chance of Merit or Distinction
- [ ] **80% attendance** requirement met (check with your tutor)

### Good-practice rules for this report
- [ ] Every claim about a method, tool or technique has a Harvard citation
- [ ] Every figure and table has a **caption** and is **mentioned in the text** ("as shown in Figure 3")
- [ ] Screenshots are readable, cropped and not blurry; sensitive data (real passwords, your machine's file paths) is hidden
- [ ] Each section ends with a short link to the next (a "bridge" sentence) so the report reads as one story
- [ ] Use **first person past tense** for what you did ("I designed..."), and present tense for facts
- [ ] Define each acronym the first time (MVC, SDLC, ERD, UML, CRUD, ORM)
- [ ] No pasted blocks of code longer than about 25 lines in the main text (put them in Appendix B)

---

## Part B. Section-by-section checklist

### Front matter (not counted in the 10,000 words)
- [ ] **Title page** shows: institution, faculty, unit title and code, assignment title, your name, your student ID, assessor, issue date, submission date, word count
- [ ] **Table of Contents** updated (right-click → Update Field), headings up to level 3
- [ ] **Table of Figures** updated after all figure captions are added
- [ ] **Table of Tables** updated after all table captions are added
- [ ] Page numbers visible in the footer; title page has no page number

### 1. Introduction (about 500 words)
- [ ] Background of Elevate Workforce Solutions and Code Art Web Technologies, in your own words
- [ ] The client's goals: equal opportunities, transparency, easy access, wider reach
- [ ] **Aim** and a list of **measurable objectives** that match the four learning outcomes
- [ ] **Scope**: three roles, features included, features excluded
- [ ] Short **report structure** paragraph (what each section contains)
- [ ] Statement that the SDLC is followed and which model (Agile, iterative) is used

### 2. Problem Definition and Requirements (about 1,200 words) *(P1, P2)*
- [ ] Description of the business problem with the **current manual process** and its weaknesses
- [ ] A clear **Problem Definition Statement** (what is needed, not how to build it)
- [ ] **Stakeholder table** with each stakeholder's needs (Job Seeker, Company, Administrator, Elevate)
- [ ] **User requirements** written from the user's point of view
- [ ] **Functional requirements** table with IDs (FR1 to FR13) and priorities
- [ ] **Non-functional requirements** table (security, usability, performance, reliability, maintainability, accessibility)
- [ ] **Constraints and assumptions** (technology, deadline, scope limits)
- [ ] **Risk review table** with category, likelihood, impact and mitigation (at least 8 risks, covering technical, security, schedule, scope, data and resource risks)
- [ ] Short discussion of the **highest-rated risks** and how they will be monitored
- [ ] Requirements are numbered so later sections can refer back to them (traceability)

### 3. Research: Methodologies, Tools and Techniques (about 1,300 words) *(P3, M2, D1)*
- [ ] **Comparison of at least three methodologies** (Waterfall, Prototyping, Agile) with strengths, weaknesses and suitability, **each cited**
- [ ] **Comparison of tools** for each of: web framework, data access, database, IDE, version control, diagram and design tools, testing tools
- [ ] **Techniques** described: OOP, MVC, repository and service layers, code-first migrations, validation, security techniques
- [ ] **Preferred choices stated clearly** (Agile, ASP.NET Core MVC on .NET 10, EF Core, SQL Server, Visual Studio, Git, xUnit)
- [ ] **Justification** for each preferred choice that refers to *this project's* requirements and risks (needed for M2)
- [ ] **Evaluation** of the solution and of the methodology by comparing the researched options, including honest **trade-offs** (needed for D1)
- [ ] Sprint plan table with dates up to 19 Jan 2027
- [ ] Any statement about .NET 10 support dates cites **Microsoft's official documentation**, not a news article

### 4. Software Design Document (about 1,800 words) *(M1)*
- [ ] System overview and **MVC architecture** diagram (Model, View, Controller, Service, Data layers) with an explanation
- [ ] **Folder structure** of the solution
- [ ] **Use case diagram** with all actors
- [ ] **UML class diagram** showing inheritance (`User` and subclasses), associations and the interfaces
- [ ] **ERD** and a table describing keys, constraints and indexes (unique email, one application per job per seeker, cascade rules)
- [ ] **Sequence diagram** for at least one key process (applying for a job) and an **activity or flow description** for login
- [ ] **Security design** (hashing, roles, ownership check, anti-forgery, file upload protection)
- [ ] **Wireframes** for all main pages (Home, Register, Login, Job list, Job details, Company dashboard, Add/Edit job, My applications, Admin)
- [ ] **Coding standards** and **implementation plan**
- [ ] **Test plan outline** and **deployment plan** (the brief says the document covers requirements, analysis, design, coding, testing and implementation)
- [ ] Every diagram has a caption and is explained in a paragraph, not just pasted

### 5. Peer Review (about 700 words) *(P4, M3, D2)*
- [ ] The **presentation** was delivered to at least one peer (screenshot of the slides, date, who attended)
- [ ] The slides covered the problem definition statement, the proposed solution and the development strategy
- [ ] **Feedback form(s) completed** by reviewers (names, date, comments), included in Appendix A
- [ ] **Feedback log table** showing each point, your response, and the reason
- [ ] **Interpretation** of the feedback: what it means for the project (needed for M3)
- [ ] **New opportunities** identified that you had not considered before the review (needed for M3)
- [ ] Clear separation of **feedback acted on** (what you changed and where) and **feedback not acted on** (and why) (needed for D2)
- [ ] Updated requirements or design diagrams if the feedback changed them (show before and after)

### 6. Implementation (about 1,500 words) *(P5, M4)*
- [ ] Development environment: versions of Visual Studio, .NET, SQL Server, EF Core, Git
- [ ] **Evidence of the preferred tools in use** (screenshots of Solution Explorer, NuGet packages, migrations, SQL Server Object Explorer, Git history) (needed for M4)
- [ ] Explanation of **how the code follows the design document** (class diagram and ERD match the real classes and tables)
- [ ] **Stage-by-stage description** (authentication, jobs and pagination, applications and dashboards, admin) with a screenshot of each working feature
- [ ] **Short, relevant code extracts** with explanation: ownership check, password hashing, pagination, file validation
- [ ] **Strict OOP shown**: abstraction, inheritance, polymorphism, encapsulation, each pointed to in the code
- [ ] **Strict MVC shown**: what lives in Models, Views and Controllers, and that views hold no business logic
- [ ] How the **Agile sprints** actually went (what was built when, what changed)
- [ ] Mention the **support documentation** (README with setup steps, seeded demo logins, this report)
- [ ] Problems met and how they were solved

### 7. Testing (about 1,200 words) *(supports M5, P6)*
- [ ] **Test strategy**: unit, functional, validation, security, usability
- [ ] **Test environment** and **test data** described
- [ ] **Completed test tables** with Actual result and Pass/Fail filled in for every test (no blank cells)
- [ ] **Evidence screenshots** referenced by figure number
- [ ] **Bug log** with each defect, severity, fix, and retest result (real bugs make the evaluation more credible)
- [ ] **Unit test run** screenshot (Test Explorer)
- [ ] **Test summary** table with planned, passed, failed and fixed counts
- [ ] **Coverage check**: every functional requirement and every high-impact risk has at least one test
- [ ] Honest note on anything not tested and why

### 8. Evaluation (about 1,500 words) *(P6, M5, D2)*
- [ ] **Performance against the Problem Definition Statement**: does the portal solve the original problem?
- [ ] **Requirement-by-requirement table**: each FR and NFR marked Met, Partly met, or Not met, with evidence and a figure number
- [ ] **Critical review of the design stage**: what worked, what you would change, did the design hold up (needed for M5)
- [ ] **Critical review of the development stage**: tools, methodology, time management, difficulties (needed for M5)
- [ ] **Critical review of the testing stage**: what the tests found and what they could not find (needed for M5)
- [ ] **Risk review revisited**: which risks happened, which did not, and how well the mitigations worked (needed for M5)
- [ ] **Justification of improvements made** because of peer feedback (needed for D2)
- [ ] **Justification of feedback not acted on** (needed for D2)
- [ ] **Opportunities for improvement and further development** (known limitations and a realistic roadmap) (needed for D2)
- [ ] **Self-reflection** on what you learned about the SDLC and about the chosen tools
- [ ] The tone is **critical and honest**, not only positive

### 9. Conclusion (about 300 words)
- [ ] Summary of what was achieved against each objective from Section 1
- [ ] Main lessons learned
- [ ] No new information that was not in the body of the report

### References and appendices (not counted in the 10,000 words)
- [ ] Reference list in **Harvard style**, alphabetical by author surname
- [ ] Every in-text citation appears in the list, and every item in the list is cited in the text
- [ ] Each web source has the URL and **access date**
- [ ] Only accepted source types (see Part A)
- [ ] **Appendix A:** completed peer review forms and the slide deck
- [ ] **Appendix B:** longer code extracts
- [ ] **Appendix C:** extra screenshots and the full test result tables if too long for Section 7

---

## Part C. Grading criteria evidence map

Tick a criterion only when you can point to **the section and figure or table** that proves it.

### Pass
| Criterion | What it needs | Where | Done |
|---|---|---|---|
| **P1** | Well-defined problem definition statement, supported by user and system requirements | Section 2 | [ ] |
| **P2** | Review of areas of risk for developing the application | Section 2.4 | [ ] |
| **P3** | Research on software development tools and techniques for the application | Section 3 | [ ] |
| **P4** | Peer review of the problem statement, proposed solution and development strategy, with feedback documented | Section 5 and Appendix A | [ ] |
| **P5** | Functional business application with support documentation | Section 6, source code, README | [ ] |
| **P6** | Review of the application's performance against the problem statement and initial requirements | Section 8.1 | [ ] |

### Merit
| Criterion | What it needs | Where | Done |
|---|---|---|---|
| **M1** | Analysis of the problem using appropriate methods, producing a well-structured software design document | Sections 2 and 4 | [ ] |
| **M2** | Justification of the chosen tools and methodology | Section 3.3 | [ ] |
| **M3** | Interpretation of peer feedback and identification of opportunities not considered before | Section 5.3 | [ ] |
| **M4** | Application built from the design document, with evidence of using the preferred tools, techniques and methodology | Section 6 | [ ] |
| **M5** | Critical review of the design, development and testing stages, including risks | Sections 7 and 8.2 | [ ] |

### Distinction
| Criterion | What it needs | Where | Done |
|---|---|---|---|
| **D1** | Evaluation of the solution and the preferred methodology by comparing the researched tools and techniques | Section 3.3 and Section 8 | [ ] |
| **D2** | Justification of improvements made because of feedback, **and** of feedback not acted on, including opportunities for further development | Sections 5.3 and 8.3 to 8.4 | [ ] |

**Remember:** Merit and Distinction require on-time submission. Distinction criteria need *judgement and comparison*, not description: use words like "because", "compared with", "however", "the trade-off was".

---

## Part D. Suggested schedule (20 Nov 2026 to 19 Jan 2027)

| Dates | Focus | Done |
|---|---|---|
| 20 to 27 Nov | Expand Sections 1 to 4 to full length; add Harvard citations; build the peer review slides and **hold the peer review**; record feedback | [ ] |
| 28 Nov to 4 Dec | Act on the feedback; update requirements and design; start the project (Stages 1 and 2) | [ ] |
| 5 to 18 Dec | Build Stages 3 to 5; keep screenshots and commits as you go; write Section 6 alongside | [ ] |
| 19 to 28 Dec | Run the full test plan; fix bugs; write Section 7; run the unit tests | [ ] |
| 29 Dec to 6 Jan | Write Section 8 (Evaluation) and Section 9 (Conclusion); finish the appendices | [ ] |
| 7 to 12 Jan | Complete the reference list; check every figure, table and caption; update the contents lists; check the word count | [ ] |
| 13 to 16 Jan | Proofread twice (once on screen, once printed or read aloud); run the plagiarism tool and fix anything flagged; get the cover sheet signed | [ ] |
| 17 to 18 Jan | **Buffer days.** Final export and upload. Do not plan to use 19 Jan | [ ] |

Adjust the dates to your own timetable, but keep the peer review early, because the feedback shapes everything after it.

---

## Part E. Word count check

| Section | Target | Actual |
|---|---|---|
| 1. Introduction | 500 | |
| 2. Problem and requirements | 1,200 | |
| 3. Research | 1,300 | |
| 4. Software design document | 1,800 | |
| 5. Peer review | 700 | |
| 6. Implementation | 1,500 | |
| 7. Testing | 1,200 | |
| 8. Evaluation | 1,500 | |
| 9. Conclusion | 300 | |
| **Total** | **10,000** | |

- [ ] Count only the body (Sections 1 to 9). Exclude the title page, contents, table of figures, table of tables and references, as agreed
- [ ] Ask your assessor whether **tables, captions and diagram text** count towards the total, then be consistent
- [ ] Final count written on the title page and on the cover sheet
- [ ] Stay within about 10% of the target, and cut padding rather than adding it

---

## Part F. Final quality checks before you submit

### Content
- [ ] Each of the four learning outcomes (LO1 to LO4) can be found in the report
- [ ] Every objective in Section 1 is answered in Sections 8 and 9
- [ ] Requirement IDs, risk IDs and test IDs are used consistently across all sections
- [ ] The class diagram, ERD and the real code all match
- [ ] The test results match the numbers in your evaluation

### Presentation
- [ ] Font, size and spacing are consistent everywhere, including tables (tables may use a smaller size if readable)
- [ ] Headings follow a consistent numbering style
- [ ] No orphan headings at the bottom of a page, no half-empty pages except before major sections
- [ ] Header and footer correct; page numbers correct after updating fields
- [ ] Spell check set to the correct English variant; proofread for typing mistakes in names and dates
- [ ] File opens correctly and images are not broken (open the final file on another computer)

### Academic integrity
- [ ] Nothing copied from textbooks, websites, other students or generated text without being rewritten and cited
- [ ] Plagiarism report checked; every flagged passage fixed or properly quoted and cited
- [ ] You can explain every part of the code and every design choice yourself, in case you are asked in a viva
- [ ] Cover sheet declaration read and signed

---

## Part G. Submission package

- [ ] Final report as a Word document (and a PDF copy if allowed)
- [ ] Signed **assignment cover sheet**
- [ ] **Presentation slides** used for the peer review
- [ ] **Source code** zipped, without `bin`, `obj`, `.vs` and `App_Data` folders
- [ ] **README** with setup steps, the database creation command and the demo logins
- [ ] Plagiarism report (if the centre asks for it)
- [ ] Submission receipt or confirmation saved before the deadline
