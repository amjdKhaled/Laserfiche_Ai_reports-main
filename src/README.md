# Laserfiche AI Report Studio

A complete enterprise .NET 8 / ASP.NET Core application that lets knowledge workers build, run, and AI-analyze reports against a Laserfiche repository — without writing SQL or touching the underlying database.

---

## Solution structure

```
src/
├── LaserficheAIReporting.sln
├── LaserficheAIReporting.Domain/           Domain models only; no dependencies
├── LaserficheAIReporting.Application/      Interfaces, services, AI models, validation
├── LaserficheAIReporting.Laserfiche/       Mock + stub real Laserfiche providers
├── LaserficheAIReporting.Reporting/        Report engine + analytics engine
├── LaserficheAIReporting.AI/               AI provider abstraction + MockAIProvider
├── LaserficheAIReporting.Infrastructure/   EF Core SQLite, repositories, DI wiring
└── LaserficheAIReporting.Web/              ASP.NET Core MVC app (controllers, views, JS)
```

All projects target **net8.0**.

---

## Phase 1 — Mock mode

Phase 1 runs entirely with mock providers.  No real Laserfiche server, no real AI API, and no SSO are required.

| Provider | Phase 1 | Phase 2 (TODO) |
|---|---|---|
| Repository data | `MockLaserficheRepositoryProvider` | `RealLaserficheRepositoryProvider` |
| Audit trail | `MockLaserficheAuditProvider` | `RealLaserficheAuditProvider` |
| Authentication | `MockLaserficheAuthenticationService` | Windows Auth / OIDC |
| AI | `MockAIProvider` | OpenAI / Azure OpenAI / Ollama |
| Export | _(not yet implemented)_ | PDF, Excel, CSV, Word |

---

## Prerequisites (Windows machine)

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (17.8+) or VS Code with the C# extension
- No database server needed — the app creates `LaserficheAIReporting.db` (SQLite) automatically on first run

---

## Running locally

```powershell
cd src
dotnet restore LaserficheAIReporting.sln
dotnet run --project LaserficheAIReporting.Web
```

Then open `https://localhost:5001` (or `http://localhost:5000`) in your browser.

---

## Configuration

All settings live in `LaserficheAIReporting.Web/appsettings.json`.

| Key | Default | Notes |
|---|---|---|
| `Laserfiche:UseMockProvider` | `true` | Set to `false` when real providers are wired |
| `Laserfiche:DefaultMockRepositoryId` | `TestEmployee` | Must be one of the four mock repo IDs |
| `Laserfiche:WebClientBaseUrl` | _(empty)_ | Set to your Web Client base URL in Phase 2 |
| `AI:Provider` | `Mock` | `Mock`, `OpenAI`, or `AzureOpenAI` in Phase 2 |
| `AI:Model` | _(empty)_ | e.g. `gpt-4o` |
| `Application:MaxReportRecords` | `5000` | Hard cap on rows returned per report |

**Never put the AI API key in `appsettings.json`.**  Use environment variables or `dotnet user-secrets`:

```powershell
cd LaserficheAIReporting.Web
dotnet user-secrets set "AI:ApiKey" "sk-..."
```

---

## Mock repositories

Four repositories are pre-loaded:

| ID | Display Name |
|---|---|
| `TestEmployee` | Test Employee Repository |
| `NewEmployeeTest` | New Employee Test Repository |
| `NewLFWorkflow` | New LF Workflow Repository |
| `LFNewRepoWF` | LF New Repository Workflow |

Switch between them using the **Settings** page or the dev banner on the Dashboard.

---

## Mock templates & data

| Template | Sample Documents |
|---|---|
| Contract | 15 contracts across Finance, IT, HR, Legal, Operations, Sales |
| Training Request | 8 training requests across all departments |
| Purchase Request | 6 purchase requests |
| Correspondence | (in workflow repositories) |

---

## Application pages

| URL | Page | Description |
|---|---|---|
| `/ReportStudio` | Dashboard | Quick-start hub; recent reports and history |
| `/ReportBuilder` | Builder | Manual + AI-driven report definition editor |
| `/ReportViewer` | Viewer | Data table with AI analyst panel |
| `/MyReports` | My Reports | Saved report definitions |
| `/Templates` | Templates | Reusable report templates |
| `/ReportHistory` | History | Execution log |
| `/Catalog` | Field Catalog | Browse templates and fields |
| `/Settings` | Settings | Repository switcher and config overview |

---

## Key design principles

1. **Interface-first** — every external dependency is behind an interface in the `Application` project.  Phase 2 only needs new implementations, not code changes.
2. **Read-only Laserfiche access** — the app never writes to Laserfiche.  All queries are read-only.
3. **No Laserfiche SQL access** — the app calls the Laserfiche Repository API only.  It never touches the underlying SQL database.
4. **EF Core / SQLite for app state** — saved reports, execution history, and templates are stored in a local SQLite file, separate from Laserfiche.
5. **AI is optional** — if the AI provider is unavailable, reports are still generated without AI analysis.

---

## Phase 2 checklist

Before connecting to a real Laserfiche environment, confirm and document:

- [ ] Laserfiche Repository API V2 base URL
- [ ] Authentication mechanism — Windows Authentication, Forms Auth, or OIDC
- [ ] Web Client base URL and deep-link URL format for entries and folders
- [ ] Audit Trail API endpoint and required permissions
- [ ] AI endpoint (Azure OpenAI, on-premises Ollama, etc.) and API key rotation policy

---

## Project references

```
Web  →  Application, Infrastructure, Laserfiche, Reporting, AI
Infrastructure  →  Application, Domain
Laserfiche      →  Application, Domain
Reporting       →  Application, Domain
AI              →  Application, Domain
Application     →  Domain
Domain          →  (no dependencies)
```

---

## License / distribution

Internal enterprise application — not for public distribution.
