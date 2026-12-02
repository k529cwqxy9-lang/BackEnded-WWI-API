# Verification record

## Local evidence

On December 2, 2026, the supplied API restored and built locally with .NET SDK 9.0.308. The initial build passed. Nineteen automated checks passed in the first complete test run. They check the actual ASP.NET request pipeline, repository customer filtering on in-memory records, limited DTO fields and delivery rules for absent, confirmed and mixed invoices.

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

An initial missing-query check identified a binding issue. BindRequired was added, and the automated request test now passes with HTTP 400. The live process must use the rebuilt version to exercise that fix.

## Boundaries

The automated suite does not require SQL Server and does not replace the real database checks. The account is a configured demonstration account, not a completed sign-in system. Multiple-invoice scenarios use test records, because the two live sample orders do not demonstrate every case.

Hosted pipeline status, final format/build/publish results and team review links will be added after verification. The final instructor review and team retrospective remain future activities until the team records them.
