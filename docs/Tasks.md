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
| Review branching and pull-request process | Antoine with all three | Feature branch and PR #1 | PR open, actual team review pending |
| Complete workflow triggers and commands | Antoine | Checkout, setup, restore, build, format, test, publish | PR build 46826231226 passed, integrated main/manual checks pending |
| Verify published artifact | Antoine | Downloadable wwi-api build artifact | Artifact verified on the successful PR run |
| Rehearse code and process explanations | All three | Each member explains their assigned files | Pending team rehearsal |
| Complete formal instructor sprint review | All three | 30-minute review of API and successful pipeline | Pending actual meeting |
| Discuss final project retrospective | All three | One or two actual points per question | Pending actual discussion |
| Submit tasks, repository link and retrospective | Craig, with team check | Final Dropbox submission | Pending final review and retrospective |

## Planning decisions

- Three members require two stories. Search and delivery reuse the same order and account context.
- The API extends the provided .NET 9 starter. The extra Lab 2 MVC app is prior-sprint reference material.
- DTOs expose only the fields needed by the UI. Repositories return entities, services map responses, and controllers handle HTTP.
- Positive order IDs are required. Unknown and other-account orders have identical responses.
- Pipeline jobs run without SQL Server. Automated checks use isolated in-memory records. Live SQL checks cover the actual demo data separately.
- The build publishes an artifact. Running against each member's local SQL Server is a separate action.
- Craig confirmed that a regular team repository is acceptable for the final project.

