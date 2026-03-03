# Feedback Clean Architecture (ASP.NET Core)

Simple .NET clean-architecture sample with:

- Username/password login
- Assessment score display
- Feedback form on the same page (agree/disagree + reason)

## Structure

- `Feedback.Domain` — entities and enums
- `Feedback.Application` — interfaces and business services
- `Feedback.Infrastructure` — in-memory repositories
- `Feedback.Web` — Razor Pages UI

## Demo Login

- Username: `demo`
- Password: `password123`

## Run

1. Install .NET 8 SDK.
2. From the repository root:

   ```powershell
   dotnet restore
   dotnet run --project .\Feedback.Web\Feedback.Web.csproj
   ```

3. Open the URL printed in terminal.