# University Management System

ASP.NET Core 10 and EF Core serve a React/Vite portal backed by SQL Server. The API is at the repository root. The React portal is in Frontend/.

## Local setup on Windows

Install the .NET 10 SDK, EF Core CLI 10, SQL Server Express, Node.js 22.12+ and npm. Use a Windows account with database access. Run these commands from the API repository in PowerShell 7. Skip the tool install if EF Core CLI 10 is already installed.

```powershell
dotnet tool install --global dotnet-ef --version "10.*"
dotnet restore
dotnet dev-certs https --trust
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ConnectionStrings__DefaultConnection = "Server=JENIL\SQLEXPRESS;Database=UMS;Trusted_Connection=True;TrustServerCertificate=True"
```

Replace the server name on another machine. Use the SQL certificate trust override only for local development.

### Credentials and first run

The seeded login is **admin@ums.com** with the Admin role. Use the password configured during initial setup. There is no shared default password. Changing the bootstrap value does not reset an existing account.

On a fresh setup, configure a private JWT signing key and an initial password of at least 12 characters. These PowerShell 7 settings last for the current terminal session.

```powershell
$env:JwtSettings__SecretKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
$env:Seed__AdminPassword = Read-Host "Choose initial admin password" -MaskInput
```

For repeat runs store `JwtSettings:SecretKey` and `Seed:AdminPassword` in .NET user secrets or your deployment secret store. Development also accepts the ignored files `.ums-jwt.local` (key only) and `.ums-seed.local` (JSON with Seed.AdminPassword). Never commit credentials or put them in Vite settings. Rotate any previously tracked key before deployment. Changing the key invalidates existing sessions.

```powershell
dotnet ef database update
dotnet build
dotnet run --launch-profile https
```

Startup adds missing built-in roles and the first admin. The API base is `https://localhost:7072/api`. Scalar is available at `https://localhost:7072/` in Development.

Open a second terminal at the repository root and start the portal.

```powershell
Set-Location .\Frontend
npm.cmd ci
npm.cmd run build
npm.cmd run dev -- --port 5173 --strictPort
```

Open `http://localhost:5173`. Set `VITE_API_BASE_URL` in the frontend .env if the API origin changes. Configure `Cors:AllowedOrigins` in appsettings.json with complete browser origins. The default is `http://localhost:5173`. Restart the API after changing settings.

## Permissions

| Feature | Admin | Faculty | Student |
| --- | --- | --- | --- |
| Dashboard and profile | University summary, own profile | Assigned semester, own profile | Own academic data |
| Roles and users | Manage | Denied | Denied |
| Masters and academic setup | Manage | Assigned exams in portal | No management pages |
| Attendance | Record and view | Record and view assigned semester | Own history and summary |
| Marks | Manage | Enter and edit assigned marks | Own results |
| Academic reports and CSV | All | Assigned semester | Denied |
| Student profile | Create and edit linked profiles | No student self-service | Own profile and contact edits |
| Announcements | Manage all | Publish and manage own, view matching feed | Matching active feed |
| Timetable | Manage slots | Own classes | Current semester and division |
| Registration | Review requests | Denied | Request next term and track decisions |
| Feedback | Individual records and summaries | Own anonymous summary | Submit once per eligible pairing, view own |
| Service requests | Review and complete | Denied | Create and track own |
| Fees | Manage fees, payments, receipts and CSV | Assigned fee catalogue only | Own balances and receipts |
| Pending action counts | Both queues | Denied | Denied |

Some shared catalogue GET endpoints allow any authenticated account. Only the three built-in roles have dashboard routes. Public signup creates a Student account. An administrator must link a profile and enroll the student. Faculty accounts are provisioned by administrators. For password recovery, an administrator verifies identity and sets a new password under Users. Leaving the password blank during editing preserves the current one.

## Main API routes

Paths are relative to `/api`. Send a bearer token on authenticated requests. Lists accept `page`, `pageSize`, `search`, `sortBy` and `sortOrder` (asc or desc).

| Method | Path | Purpose |
| --- | --- | --- |
| POST | Auth/login, Auth/register | Authenticate or register |
| GET | Auth/student-role | Public signup role ID |
| GET | Me/profile | Signed-in user's profile |
| PUT | Me/profile/photo | Student or Faculty photo upload for the signed-in profile only |
| GET | Dashboard/summary, FacultyDashboard/summary, StudentDashboard/summary | Role dashboards |
| GET, POST | Role, User, Department, Course, Semester, Subject, Student, Faculty, Enrollment, Exam, Marks, Attendance | Paged lists and creation |
| GET, PATCH, DELETE | Each resource above followed by /{id} | Read, update or delete one record |
| POST | AttendanceLog/mark | Bulk daily attendance and summary update |
| GET | AttendanceLog, AttendanceLog/enrollment/{id} | Attendance history |
| GET, PUT, DELETE | AttendanceLog/{id} | Single daily entry |
| GET | Reports/students, Reports/attendance, Reports/results | Paged reports or CSV with format=csv |

Reports support semesterId and search. Student lists accept division, attendance accepts subjectId, fromDate, toDate and belowThreshold, and results accept examId. CSV includes all matching rows. Dates use YYYY-MM-DD.

### Campus services

The admin dashboard links the pending registration and service request counts to the respective review screens. Counts include only Pending rows. Select Pending in the review screen to isolate the queue. Students can register from the dashboard or Registration in the sidebar. The fee summary links to My Fees. Faculty and students see announcements and today's classes. The weekly timetable uses Monday as day 1 and Sunday as day 7.

| Method | Path relative to /api | Purpose |
| --- | --- | --- |
| GET | AdminInsights/pending-actions | Admin only. Returns pendingRegistrations and pendingServiceRequests inside data |
| PATCH | Me/profile | Student contact fields only. Unknown fields are rejected |
| GET | Announcement, Announcement/latest, Announcement/manage | Feed, latest by type and author management list |
| POST, PUT, DELETE | Announcement, Announcement/{id} | Publish, revise or remove |
| GET | Timetable, Timetable/my | Scoped list and seven-day schedule |
| POST, PUT, DELETE | Timetable, Timetable/{id} | Maintain slots. Overlaps by teacher or semester and division are rejected |
| POST, GET | SemesterRegistration, SemesterRegistration/my-status | Student submission and personal eligibility |
| GET, PATCH | SemesterRegistration, SemesterRegistration/{id}/review | Admin list and approval or rejection |
| GET, POST | Feedback/options, Feedback/my, Feedback | Student choices, history and submission |
| GET | Feedback, Feedback/summary, Feedback/my-summary | Admin detail and aggregates, faculty aggregate and comments |
| POST, GET | ServiceRequest, ServiceRequest/my | Submit and track a request |
| GET, PATCH | ServiceRequest, ServiceRequest/{id}/review | Admin list and review |
| GET, POST | FeeStructure | Scoped catalogue and admin creation |
| GET, PUT, DELETE | FeeStructure/{id} | Admin detail, update and removal |
| GET, POST | FeePayment | Admin payment history and recording |
| GET | Fee/my, Fee/student/{studentId} | Student balances and history, admin balance lookup |
| GET | Fee/receipt/{paymentId}, Fee/defaulters | Owner or admin receipt, admin outstanding report with optional format=csv |

Use POST on collection paths for creation. Use PUT or DELETE with the ID for individual announcements and timetable slots. Student IDs come from the signed-in account for self-service requests. Faculty comments omit student identity fields but may contain personal details typed by the author.

### Database upgrades

Apply EF migrations in order. For an existing installation, first restore a backup to a separate test database, point ConnectionStrings__DefaultConnection at the copy, verify the database name and compare existing row counts before and after the upgrade. Run dotnet ef database update or Update-Database in Visual Studio. Never commit the copied database or credentials.

| Migration | Schema and behavior |
| --- | --- |
| AddRichStudentProfile | Extends Students with birth date, gender, blood group, address, parent contacts and status |
| AddAnnouncementsAndTimetable | Announcement and Timetable. A student's latest active enrollment determines semester and division |
| AddSemesterRegistration | SemesterRegistration. One request per student, semester and academic year. Approval creates a missing Enrollment with the next division roll number |
| AddFeedbackAndServiceRequests | Feedback and ServiceRequest. Feedback is unique per student, faculty, subject and semester. Completed and rejected requests are closed |
| AddFeeManagement | FeeStructure and FeePayment. Amounts are decimal(18,2). Unique receipts are generated when an admin records a payment |

The dashboard integration requires no additional migration. Fees apply to distinct active semester enrollments. Payments are records only. No money is transferred. Inactive fees are excluded from current balances while receipts remain available. Fees with payments cannot be deleted. The open balance cannot be exceeded.

### Marks, downloads and profile photos

- Each recorded subject is out of 100. Internal and external marks are added. Exam percentage averages the subjects recorded for one enrollment and exam. Overall percentage averages all recorded marks for the student. Missing marks are excluded and a recorded zero counts.
- The Results report includes both subject and exam percentages. Filtering the report by subject name does not change the underlying exam average. The React portal generates a PDF from the same filtered CSV. Use PDF only for a single download or Download last PDF if the browser blocks multiple downloads.
- Students and faculty can choose an image in My Profile. Upload a JPEG, PNG or WebP file up to 5 MB using multipart field `photo`. The server checks the signed-in user, crops to a centered 256 by 256 JPEG, strips metadata and stores the data URL in the existing Photo column. An administrator cannot set a profile photo through Student or Faculty management.
- Restore NuGet packages for ImageSharp and run `npm.cmd ci` in Frontend/ for jsPDF and AutoTable. No database migration is needed for these features.

### Example response

```json
{"success":true,"message":"Request successful.","data":{"items":[],"totalCount":0,"totalPages":0,"page":1,"pageSize":10},"errors":null}
```

On failure inspect the HTTP status, message and errors. A 401 requires login and a 403 indicates insufficient permission. CSV returns a file. Never log passwords or tokens.

## Smoke test

1. Sign in as Admin. Create a department, course, semester and subject. Link Student and Faculty users to profiles and create an active enrollment.
2. Add a Midterm, Final, Unit Test or Practical. Sign in as Faculty, mark attendance and record marks for the same semester. The marks form assumes a maximum total of 100.
3. Check that the Student sees only their attendance and marks. Verify upcoming exams and attendance below 75% on the Admin dashboard. Each list shows at most five rows.
4. Check search, sorting, paging and filtered CSV exports. Test a missing required field and cancel a delete confirmation. Verify that signing out blocks protected routes.

5. Check a student profile contact update and verify a change to enrollment number fails. Publish a semester-specific notification and verify recipients. Check a timetable slot in the matching division and try a conflicting slot.
6. Submit a registration and a service request. Refresh the admin dashboard and check both counts increase by one. Approve the registration and review the service request. Refresh and check both counts return to their initial values. Check the student enrollment and request status.
7. Submit feedback twice for the same teacher and subject. Verify the duplicate fails and the faculty summary has no student identifiers.
8. Create a fee for an active semester. Record a partial payment, try an overpayment, then settle the balance. Refresh the student dashboard after each step. Check receipt printing and verify another student receives HTTP 403 for the receipt.
