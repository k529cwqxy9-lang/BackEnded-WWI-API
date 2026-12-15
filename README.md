# BackEnded WWI API

## About WWI-API

This COMP268 final project extends the instructor-provided .NET 9 Web API for Wide World Importers. It implements the Find a Past Order and Check Delivery Status stories from our Lab 1 planning and Lab 2 Customer Order Portal sprint.

The controller handles HTTP requests, services map entities to DTOs and calculate delivery information, and the repository reads WWI through Entity Framework Core. Swagger provides an interactive way to demonstrate the endpoints.

## The Development Team

Team BackEnded

| Member | Role | Responsibility |
| --- | --- | --- |
| Brian DeJesus | Developer | Repository queries, order service and delivery rules |
| Craig Mejorada | Developer | DTOs, controller validation, Swagger checks and review preparation |
| Antoine Mekonnen | Operations specialist | README, workflow, branch process and build artifact |

All members share planning, peer review, troubleshooting, the formal review and retrospective. These are task assignments, not a claim that each person authored every prepared file. Each owner should inspect, run and explain their assigned work.

## Project Vision

The Customer Order Portal gives Wide World Importers customers one place to find past orders and see whether a delivery has been confirmed. Customers can also copy items from a previous order into their cart, saving time when they need to buy the same products again.

This is the vision from BackEnded Lab 1.docx. The final implements search and delivery confirmation. Reordering remains in the backlog.

## Current Features

- Find a past order by its number and return its date.
- Open the order's item descriptions and quantities.
- Return the same no-match response for missing and other-account orders.
- Show recorded delivery confirmation or an unconfirmed status and expected date.
- Validate missing, nonnumeric, zero and negative order numbers.

The demo account is fixed by server configuration to CustomerID 11. The caller cannot select another customer through an endpoint parameter. This continues the Lab 2 demonstration account. Production sign-in is future work. The multiple-invoice rule requires confirmation on every associated invoice and uses the latest date. The team should confirm partial-delivery expectations during review.

The full stories and criteria are in [User Stories](docs/User%20Stories.md). The [Business Process Flow](docs/Business%20Process%20Flow.md) maps the customer actions, decisions and WWI fields.

## Branching Convention

- `main` contains integrated work.
- `feature/order-search-delivery` contains API and verification changes.
- Use `ops/build-pipeline` for future pipeline-only changes; the initial workflow is included in `feature/order-search-delivery`.
- Later fixes use `fix/short-description`.

Create a branch from the latest main, commit a focused change and open a pull request into main. Have a teammate inspect the diff and build results, address the comments, then merge. Visual Studio's Git Changes and Pull Requests tools can perform this process. Each person uses their own account and records their actual contribution. Never commit database passwords, local build output or the database backup.

## Run locally

While [PR #1](https://github.com/k529cwqxy9-lang/BackEnded-WWI-API/pull/1) is open, select `feature/order-search-delivery` in GitHub before downloading the source. Main still contains the starter until the pull request is merged.

Use .NET SDK 9 and SQL Server with WideWorldImporters. The default connection in appsettings.json uses localhost and Windows authentication. Update that server setting if your local instance differs. The included DemoCustomerId is 11.

```powershell
dotnet restore WWI.WebAPI.sln
dotnet build WWI.WebAPI.sln
dotnet run --project WWI.WebAPI.csproj --launch-profile http
```

Open `http://localhost:5160/swagger`. Run `/dbtest` first. The API only reads data and does not run migrations or change WWI records.

| Request | Example result |
| --- | --- |
| GET /api/orders?orderId=71370 | Order 71370 and its date |
| GET /api/orders/71370 | Two item descriptions and quantities |
| GET /api/orders/71370/delivery | Delivered on 2016-04-29 |
| GET /api/orders/73595/delivery | Unconfirmed, expected 2016-06-01 |
| GET /api/orders/73594 | 404, No matching order found. |
| GET /api/orders/999999 | Same generic 404 response |
| GET /api/orders?orderId=-1 | 400 validation response |
| GET /api/orders?orderId=0 | 400, order numbers must be positive |
| GET /api/orders?orderId=abc | 400, a number is required |
| GET /api/orders?orderId= | 400, an empty value is invalid |
| GET /api/orders | 400, the orderId parameter is required |

The same read-only examples are in [WWI.WebAPI.http](WWI.WebAPI.http). Start the API, then open the file in Visual Studio or VS Code with an HTTP request extension and send each request separately. Check the status code as well as the response body: the missing, other-account and invalid-input examples deliberately return 404 or 400. These sample order results assume the supplied WWI database and DemoCustomerId 11.

Swagger shows the response DTOs and status codes. JSON dates use ISO format. These examples are historical WWI sample records.

## Build and verification

```powershell
dotnet format WWI.WebAPI.sln --verify-no-changes --no-restore
dotnet test WWI.WebAPI.sln --configuration Release
dotnet publish WWI.WebAPI.csproj --configuration Release --output artifacts/api
```

The workflow runs for main pushes, pull requests into main and manual execution. Its build job checks out the code, sets up .NET, restores dependencies, builds, checks formatting, runs tests and publishes the API. It uploads the published files as the `wwi-api` artifact. Publishing prepares the application files. It does not connect a hosted runner to a member's local database.

The supplied EF model mappings are retained. The formatting check covers the C# solution, including API and test code.

## Project records

- [Tasks and owners](docs/Tasks.md)
- [Verification evidence](docs/Verification.md)
- [Final project retrospective record](docs/Retrospective.md)

The final review, team peer review and retrospective must record actual activities. Craig confirmed that the team may use a regular GitHub repository. The final submission requires tasks, the repository link and the completed final-project retrospective.

## Starter and references

The starting code and EF mappings came from COMP268Project.zip supplied through Brightspace. The original LICENSE.txt is retained. The selected stories, account example and process continue Team BackEnded's final Lab 2 submission. Pipeline commands follow [GitHub's .NET guide](https://docs.github.com/en/actions/tutorials/build-and-test-code/net) and [Microsoft's dotnet format reference](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-format).
