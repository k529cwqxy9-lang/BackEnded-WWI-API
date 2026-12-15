# Verification record

## Local evidence

On December 2, 2026, the API restored and built locally with .NET SDK 9.0.308. The final Release build had zero errors and zero warnings. The formatting verification passed, all 19 automated checks passed, and publish succeeded. The checks exercise the ASP.NET request pipeline, repository customer filtering on in-memory records, limited DTO fields and delivery rules for absent, confirmed and mixed invoices.

Read-only SQL queries and the running API confirmed the following sample records in localhost WideWorldImporters. No database updates or migrations were used.

| Request | Expected outcome | Observed outcome |
| --- | --- | --- |
| /dbtest | Database reachable | HTTP 200, Connected |
| /api/orders?orderId=71370 | Order number and 2016-04-28 | HTTP 200, matched |
| /api/orders/71370 | Two descriptions, quantities 10 and 216 | HTTP 200, matched |
| /api/orders/71370/delivery | Delivered, 2016-04-29 | HTTP 200, matched |
| /api/orders/73595/delivery | Unconfirmed, expected 2016-06-01 | HTTP 200, matched |
| All three lookups for 73594 | Other-account order hidden | HTTP 404, generic no-match message |
| Search 999999 | Missing order | HTTP 404, same message |
| Negative or nonnumeric input | Input validation | HTTP 400 |

An initial missing-query check identified a binding issue. BindRequired was added. Both the automated request test and the rebuilt live API now return HTTP 400. The final live verification passed 22 HTTP checks, including Swagger UI, the OpenAPI document, successful lookups, all three lookup types refusing other-account and missing orders, and invalid input cases.

## GitHub Actions evidence

[Pull-request build 46826231226](https://github.com/k529cwqxy9-lang/BackEnded-WWI-API/actions/runs/46826231226) completed successfully on December 2, 2026. Job 143271874783 passed checkout, SDK setup, restore, build, formatting, tests, publish and artifact upload. The wwi-api artifact was present and contained about 7.16 MB of published files.

[Pull request 1](https://github.com/k529cwqxy9-lang/BackEnded-WWI-API/pull/1) records the implementation diff and integration review. The original starter contains an incomplete workflow, so its baseline main runs failed before this change. The completed workflow passed for the implementation pull request.

## Boundaries

The automated suite does not require SQL Server and does not replace the real database checks. The account is a configured demonstration account, not a completed sign-in system. Multiple-invoice scenarios use test records, because the two live sample orders do not demonstrate every case.

The successful run verifies the pull-request trigger. The YAML also includes main pushes and workflow_dispatch. Verify the integrated main run after merging and demonstrate the manual trigger before the instructor review. The final instructor review and team retrospective remain future activities until the team records them.


## Independent Verification - Brian DeJesus

On December 14, 2026, I verified the application on my local development environment.

- Dependency restore completed successfully.
- Release build completed successfully.
- Code formatting verification passed.
- All 19 automated tests passed.
- API publish completed successfully.
- Swagger and the WideWorldImporters database connection worked.

| Test | HTTP Status | Result |
| --- | --- | --- |
| Database connection | 200 | Passed |
| Find order 71370 | 200 | Passed |
| Order details 71370 | 200 | Passed |
| Confirmed delivery 71370 | 200 | Passed |
| Unconfirmed delivery 73595 | 200 | Passed |
| Other-account order 73594 | 404 | Passed |
| Nonexistent order 999999 | 404 | Passed |
| Invalid order number -1 | 400 | Passed |

All eight live API tests returned the expected results. Server-side input validation was verified using curl. No API code changes were required.
