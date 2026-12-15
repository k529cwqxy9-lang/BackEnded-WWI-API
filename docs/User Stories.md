# BackEnded user stories

The final implements the two stories selected in Lab 2. The team has three members, so the final project requires two stories.

## Find a Past Order

As a customer, I want to search my order history by order number, so that I can quickly find the order I am looking for.

Acceptance criteria from Lab 2

1. On My Orders, the customer enters an order number and selects Search. A match from their account shows the order number and order date.
2. Selecting that order opens its descriptions and quantities.
3. An unknown order and another account's order both show No matching order found.

API mapping

- GET `/api/orders?orderId=71370` returns the number and date.
- GET `/api/orders/71370` returns descriptions and quantities.
- A missing or other-account order returns HTTP 404 with the same message.
- Invalid, empty, or missing numbers return HTTP 400. The API uses HTTP validation responses, while the Lab 2 MVC page used a generic input message.

## Check Delivery Status

As a customer, I want to check delivery confirmation for an order, so that I can see when delivery was confirmed or when it was expected.

Acceptance criteria from Lab 2

1. A recorded invoice confirmation appears as Delivered with the confirmation date.
2. No invoice or missing confirmation appears as Delivery not confirmed.
3. An unconfirmed order shows its expected delivery date when available.

API mapping

- GET `/api/orders/71370/delivery` returns Delivered and 2016-04-29.
- GET `/api/orders/73595/delivery` returns Delivery not confirmed. and expected date 2016-06-01.
- A delivered response has a null expected date. An unconfirmed response has a null confirmation date.

## Scope and assumptions

The demo account is CustomerID 11, configured on the server as DemoCustomerId. Every lookup filters by that account. The request cannot choose a different customer ID. This continues Lab 2's fixed-account demonstration. Real sign-in and production authorization remain future work.

For multiple invoices, the implementation requires at least one invoice and a confirmation on every associated invoice. It uses the latest confirmation date. This continues the team's Lab 2 rule and has automated coverage. The rule has not been recorded as instructor-approved and does not prove that every ordered line has been invoiced.

ExpectedDeliveryDate is required by the supplied WWI model. The response DTO makes it nullable so delivered responses can omit the estimate by returning null. No database schema or data changes are needed.

Reorder Items and Download an Invoice remain in the backlog.
