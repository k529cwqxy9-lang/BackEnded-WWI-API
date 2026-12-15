# Customer order process

This process continues the Lab 2 screens and makes their API and data mappings explicit. The Lab 2 instructor asked where the business process flow was, so this file identifies the actions and decisions in one place.

## Search

The customer enters an order number on My Orders. The client requests GET `/api/orders?orderId={number}`. Model binding and Range validation reject missing, nonnumeric, zero, negative, and out-of-range values with HTTP 400.

OrdersController supplies the configured demonstration customer ID to OrderService. OrderRepository reads Sales.Orders using both OrderID and CustomerID. An owned order returns its number and date with HTTP 200. A missing or other-account order returns HTTP 404 with No matching order found. The customer can correct the number and search again.

Lab 2 screens 01, 02, 03, 05 and 07 demonstrate these actions.

## Open details

The customer selects the order number. The client requests GET `/api/orders/{orderId}`. The repository checks OrderID and CustomerID again, then loads the related Sales.OrderLines through OrderID. The service maps only Description and Quantity into OrderLineDTO and includes the order number and date. An unmatched lookup returns the same generic 404 response.

Lab 2 screens 04 and 06 demonstrate the details.

## Show delivery

The client requests GET `/api/orders/{orderId}/delivery` for the Delivery section. The repository checks the account again and loads related Sales.Invoices using OrderID. DeliveryService applies these decisions.

1. No order match returns the generic HTTP 404 response.
2. At least one invoice and all confirmation times present returns Delivered with the latest confirmation date.
3. No invoice or any missing confirmation returns Delivery not confirmed. with the expected order date.

Expected delivery is an estimate. Confirmed invoice delivery is separate data. The team should confirm partial-delivery expectations with the instructor during the final review.

Lab 2 screens 04 and 06 demonstrate the confirmed and unconfirmed branches.

## WWI data mapping

| WWI table | Fields | Use |
| --- | --- | --- |
| Sales.Orders | OrderID, CustomerID, OrderDate | Scoped search and details |
| Sales.Orders | ExpectedDeliveryDate | Unconfirmed delivery estimate |
| Sales.OrderLines | OrderID, OrderLineID, Description, Quantity | Join and stable item ordering |
| Sales.Invoices | OrderID, ConfirmedDeliveryTime | Confirmation and latest date |

The customer can return to My Orders and repeat the search. SQL connection failures produce an error response and a server log entry. They do not become no-match responses.
