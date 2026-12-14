# BackEnded final project tasks

Roles assigned during planning at Craig's request. The owner is responsible for reviewing and demonstrating the assigned area. Implementation prepared with assistance still needs each member's own review, execution and understanding. The table records technical evidence separately from member completion.

| Member | Role | Main responsibilities |
| --- | --- | --- |
| Brian DeJesus | Developer | Order repository, order and delivery services, database results |
| Craig Mejorada | Developer | DTOs, controllers, Swagger validation, review walkthrough |
| Antoine Mekonnen | Operations specialist | README, branching process, workflow, build artifact |
| All three | Shared | Sprint planning, peer review, troubleshooting, formal review, retrospective |

| Task | Owner | Expected evidence | Current state |
| --- | --- | --- | --- |
| Confirm two Lab 2 stories and acceptance criteria | All three | User Stories.md and team agreement | Scope prepared, team confirmation pending |
| Carry forward the Lab 1 vision | Antoine | Project Vision in README | Exact wording included from BackEnded Lab 1.docx |
| Review DTO field selection | Craig with Antoine | Four DTO classes and field mapping | Implemented, owner review pending |
| Implement account-scoped order access | Brian | OrderRepository and ownership tests | Implemented, local tests passed |
| Map order summaries and line details | Brian | OrderService and real order response | Implemented, local endpoint checks passed |
| Apply confirmation and expected-date rules | Brian | DeliveryService and invoice edge cases | Implemented, local tests passed |
| Add GET actions and HTTP validation | Craig | OrdersController, Swagger, 200/400/404 checks | Implemented, local checks passed |
| Repair configuration and confirm WWI access | Brian with Craig | /dbtest and real database queries | Locally verified |
| Review branching and pull-request process | Antoine with all three | Feature branch and pull requests | Brian approved PR #1; Craig's reviews of #2 and #3 and Antoine's review are pending |
| Complete workflow triggers and commands | Antoine | Checkout, setup, restore, build, format, test, publish | PR build 47964307656 passed before Brian's additions; combined, main and manual checks pending |
| Verify published artifact | Antoine | Downloadable wwi-api build artifact | Artifact verified on the successful PR run |
| Rehearse code and process explanations | All three | Each member explains their assigned files | Pending team rehearsal |
| Complete formal instructor sprint review | All three | 30-minute review of API and successful pipeline | Pending actual meeting |
| Discuss final project retrospective | All three | One or two actual points per question | Pending actual discussion |
| Submit tasks, repository link and retrospective | Craig, with team check | Final Dropbox submission | Pending final review and retrospective |

## Review handoff - December 14, 2026

Brian approved [PR #1](https://github.com/k529cwqxy9-lang/BackEnded-WWI-API/pull/1) and submitted two follow-up pull requests. [PR #2](https://github.com/k529cwqxy9-lang/BackEnded-WWI-API/pull/2) records his independent verification: 19 automated tests and eight live API checks passed on his laptop. [PR #3](https://github.com/k529cwqxy9-lang/BackEnded-WWI-API/pull/3) adds six tests; Brian reports 25 passing tests after those additions. Both follow-ups are awaiting Craig's review and target the feature branch. Their results are Brian's reported checks, not completion of Craig's assigned work.

### Craig's remaining checks

- [ ] Review the four DTOs and confirm the JSON only contains the required fields.
- [ ] Run the API locally. Check order search, item details and both delivery outcomes in Swagger.
- [ ] Check 400 responses for missing, empty, zero, negative and nonnumeric order IDs. Confirm missing and other-account orders return the same 404 response.
- [ ] Trace the controller dependencies through Program.cs to the services and repository. Be ready to explain the configured customer account.
- [ ] Read the changes in PR #2 and PR #3. Check the verification record and what each new test asserts; approve only after reviewing them.
- [ ] Record the date, commands and actual results of these checks in Verification.md. Note any failures and fixes.
- [ ] Rehearse the controller, DTO and Swagger part of the walkthrough.

### Integration and team checks

1. After Craig's reviews, merge PR #2 and PR #3 into `feature/order-search-delivery`.
2. Run restore, Release build, formatting, tests and publish on the combined branch. Expect 25 tests with Brian's six additions included. Recheck the live API examples.
3. Antoine reviews the workflow, README and artifact, and records his own results. PRs targeting the feature branch do not automatically run the current workflow; it only checks PRs into main.
4. Check the updated PR #1 build and have the team review the combined changes before merging it into main.
5. Confirm the main build passes, demonstrate the manual workflow and refresh any local demo or submission copy from main.
6. Complete the instructor review and the team's final retrospective, then submit the task record, repository link and retrospective.

Unchecked items stay open until the responsible member completes them. This handoff does not record an approval, merge or test run on Craig's behalf.

## Planning decisions

- Three members require two stories. Search and delivery reuse the same order and account context.
- The API extends the provided .NET 9 starter. The extra Lab 2 MVC app is prior-sprint reference material.
- DTOs expose only the fields needed by the UI. Repositories return entities, services map responses, and controllers handle HTTP.
- Positive order IDs are required. Unknown and other-account orders have identical responses.
- Pipeline jobs run without SQL Server. Automated checks use isolated in-memory records. Live SQL checks cover the actual demo data separately.
- The build publishes an artifact. Running against each member's local SQL Server is a separate action.
- Craig confirmed that a regular team repository is acceptable for the final project.

