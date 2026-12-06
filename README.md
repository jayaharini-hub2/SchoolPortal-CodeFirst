# School Portal – EF Code First + React Full-Stack App

ASP.NET Core 8 Web API + **Entity Framework Core (Code First)** + SQL Server + **React + TypeScript + Axios**, with JWT login (token kept in **sessionStorage**) and role-based access.

| Role | Can do |
|---|---|
| Student | View courses (read only) |
| Teacher | Add, view, edit and delete courses |

Seed login created by the first migration: **teacher@school.com / Teacher@123**

## Projects

| Folder | What it is |
|---|---|
| `SchoolPortal.Api/` | Web API: Controllers → Services → EF Core Repositories → `AppDbContext`. Serves the built React app from `wwwroot/`. |
| `SchoolPortal.Api/Migrations/` | Created by `Add-Migration`; builds the database |
| `SchoolPortal.Api.Tests/` | xUnit + Moq backend unit tests |
| `SchoolPortal.Client/` | React + TypeScript frontend (`src/`) and Jest + React Testing Library tests |
| `SchoolPortal.Selenium.Tests/` | Selenium WebDriver end-to-end tests (C# + xUnit) |
| `Database/practice_queries.sql` | JOIN / subquery practice for SSMS |

## Run it

1. Check the connection string in `SchoolPortal.Api/appsettings.json`.
2. Package Manager Console: `Add-Migration InitialCreate`, then `Update-Database`.
3. Once: `cd SchoolPortal.Client` → `npm install`.
4. Visual Studio: choose **IIS Express**, press **F5** → `https://localhost:44390`.

## Test it

```bash
dotnet test SchoolPortal.Api.Tests                  # backend unit tests
cd SchoolPortal.Client && npm test                  # frontend unit tests
# start the app (Ctrl+F5), then:
dotnet test SchoolPortal.Selenium.Tests             # end-to-end browser tests
```

Full step-by-step instructions: [GUIDE.md](GUIDE.md).
