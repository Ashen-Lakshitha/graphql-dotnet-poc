# GraphQL POC: How the Project Works

Dec 8, 2026 · Ashen

The project is a .NET 10 solution with three services: UsersService and OrdersService talk to each other directly, over REST by default and over GraphQL on a demo endpoint, and a gateway lets clients fetch users and orders either with one GraphQL query or with plain REST calls.

## At a glance

```mermaid
flowchart TB
  C["Client (Postman, app)"] -->|"GraphQL /graphql or REST /api"| GW["Gateway (GraphQL + REST)<br/>GraphQL POC project, port 4000"]
  GW -->|REST| U["UsersService :4001<br/>REST GET /users/:id<br/>GraphQL POST /graphql"]
  GW -->|REST| O["OrdersService :4002<br/>POST /orders<br/>POST /orders/graphql-demo"]
  O -->|"REST (default)"| U
  O -.->|"GraphQL (demo)"| U
```

There are two kinds of traffic. Service to service: OrdersService calls UsersService before it creates an order. Client to backend: the gateway accepts GraphQL queries on /graphql and REST calls on /api, and calls both services over REST.

## Project structure

The solution `GraphQL POC.slnx` holds three ASP.NET Core projects. Each uses the same layers: controllers receive HTTP requests, services hold the logic, and data lives in memory (it resets on restart). `Program.cs` in each project only wires up dependency injection and routing.

```text
GraphQL POC/                      Gateway project (port 4000)
├─ Program.cs                     startup: HTTP clients, REST controllers, GraphQL server
├─ GraphQL/                       Query, Mutation, UserExtensions, OrderExtensions,
│                                 GraphQLErrorFilter, GraphQLSetup (limits)
├─ Services/                      UsersApi, OrdersApi, HttpClientExtensions (REST clients)
├─ Controllers/                   UsersController, OrdersController (REST /api), HealthController
├─ Middleware/ Models/ Exceptions/ Options/
├─ GraphQL POC.http               ready-made test requests
├─ UsersService/                  port 4001
│  ├─ Controllers/UsersController   REST: GET /users, GET /users/{id}
│  ├─ GraphQL/Query                  GraphQL: user(id), users
│  ├─ Services/UserService           in-memory users
│  └─ Middleware/GlobalExceptionHandler, Exceptions/
└─ OrdersService/                 port 4002
   ├─ Controllers/OrdersController  POST /orders, POST /orders/graphql-demo, GET /orders
   ├─ Services/OrderService         business logic
   ├─ Services/UsersClient          calls UsersService (REST or GraphQL)
   ├─ Data/InMemoryOrderStore       in-memory orders
   └─ Middleware/GlobalExceptionHandler, Exceptions/
```

| Class | Project | Job |
| --- | --- | --- |
| `UsersController` | UsersService | REST endpoints for users; throws `NotFoundException` for unknown ids |
| `Query` | UsersService | GraphQL resolvers `user(id)` and `users`, using the same `IUserService` as the controller |
| `UserService` | UsersService | Holds the users list (John Doe, Nimali Silva) |
| `OrdersController` | OrdersService | Receives order requests and passes the lookup mode (REST or GraphQL) to `OrderService` |
| `OrderService` | OrdersService | Looks up the user through `UsersClient`, then saves the order |
| `UsersClient` | OrdersService | Typed `HttpClient` with two methods: `GetUserViaRestAsync` and `GetUserViaGraphQLAsync` |
| `InMemoryOrderStore` | OrdersService | Thread-safe in-memory list of orders (seeded with 101, 102, 103) |
| `Query`, `Mutation` | Gateway | GraphQL entry points for clients |
| `UserExtensions`, `OrderExtensions` | Gateway | Add `User.orders` and `Order.user` fields that call the other service |
| `UsersApi`, `OrdersApi` | Gateway | Typed REST clients for the two services |
| `GlobalExceptionHandler` | Users/Orders | Turns exceptions into ProblemDetails responses |
| `GraphQLErrorFilter` | Gateway, UsersService | Turns exceptions into GraphQL errors with a code |
| `UsersController`, `OrdersController` | Gateway | REST endpoints for clients under `/api`, using the same `UsersApi` and `OrdersApi` as the GraphQL resolvers |

## Flow 1: create an order with a REST user lookup

This is the main service-to-service flow: OrdersService will only save an order for a user that exists in UsersService.

```mermaid
sequenceDiagram
  participant C as Client
  participant OC as OrdersController
  participant OS as OrderService
  participant UC as UsersClient
  participant US as UsersService :4001
  participant ST as InMemoryOrderStore
  C->>OC: POST /orders
  OC->>OS: CreateAsync(Rest)
  OS->>UC: GetUserViaRest
  UC->>US: GET /users/1
  US-->>UC: 200 + user
  UC-->>OS: UserDto
  OS->>ST: Add(order)
  ST-->>OS: order 104
  OS-->>OC: result
  OC-->>C: 201 Created
```

1. The client sends `POST http://localhost:4002/orders` with `{ "userId": 1, "item": "Monitor", "total": 300 }`.
2. ASP.NET Core checks the body against `NewOrderRequest` (user id positive, item 1 to 100 characters, total 0.01 to 1,000,000). Invalid bodies get a 400 here and go no further.
3. `OrdersController.Create` calls `OrderService.CreateAsync(request, UserLookupMode.Rest)`.
4. `OrderService` asks `UsersClient.GetUserViaRestAsync(1)`, which sends `GET http://localhost:4001/users/1`. The HTTP client times out after 5 seconds.
5. In UsersService, `UsersController.GetById` asks `UserService` for user 1 and returns `200` with `{ id, name, email }`, or throws `NotFoundException` (404) if there is no such user.
6. Back in OrdersService, `UsersClient` maps 404 to `null` and returns a `UserDto`. If the result is `null`, `OrderService` throws `UserNotFoundException` (400).
7. `OrderService` saves the order in `InMemoryOrderStore`, which gives it the next id (104).
8. The controller returns `201 Created` with the order, the user's name and `"validatedVia": "rest"`.

## Flow 2: create an order with a GraphQL user lookup

`POST /orders/graphql-demo` follows exactly the same path as Flow 1. Only the call from OrdersService to UsersService changes:

1. `OrdersController.CreateViaGraphQL` passes `UserLookupMode.GraphQL` to `OrderService`.
2. `UsersClient.GetUserViaGraphQLAsync` sends `POST http://localhost:4001/graphql` with a query and a variable:

   ```json
   { "query": "query($id: Int!){ user(id:$id){ id name } }", "variables": { "id": 2 } }
   ```

3. In UsersService, Hot Chocolate parses and validates the query, checks depth and cost limits, and runs the `Query.GetUser` resolver, which calls the same `IUserService` as the REST controller.
4. UsersService replies `200 OK` with only the two fields asked for: `{ "data": { "user": { "id": 2, "name": "Nimali Silva" } } }`.
5. `UsersClient` checks the body for an `errors` array (GraphQL failures still return 200), then reads `data.user`. If it is `null`, the user does not exist.
6. The rest is shared with Flow 1: `OrderService` saves the order and the response says `"validatedVia": "graphql"`.

So the visible difference is in the call: one `POST` to `/graphql` with a query instead of `GET /users/{id}`, fewer fields returned, and "not found" as `null` instead of HTTP 404.

## Flow 3: client query through the GraphQL gateway

The client asks for a user and their orders in one request; the gateway gets the two parts from two services and joins them.

```graphql
{ user(id: 1) { name email orders { id item total } } }
```

```mermaid
sequenceDiagram
  participant C as Client
  participant GW as GraphQL gateway :4000
  participant US as UsersService :4001
  participant OS as OrdersService :4002
  C->>GW: POST /graphql (query)
  Note over GW: Validate depth and cost
  GW->>US: Query.GetUser: GET /users/1
  US-->>GW: 200 user
  GW->>OS: UserExtensions.GetOrders: GET /orders?userId=1
  OS-->>GW: 200 orders
  GW-->>C: 200: user with orders
```

1. The client sends the query to `POST http://localhost:4000/graphql`.
2. Hot Chocolate parses the query, checks it against the schema, and rejects it if it is too deep or too costly.
3. The `user` field runs `Query.GetUser`, which calls `UsersApi` → `GET http://localhost:4001/users/1`.
4. The `orders` field is not part of the user data. `UserExtensions.GetOrders` adds it: it takes the user's id and calls `OrdersApi` → `GET http://localhost:4002/orders?userId=1`.
5. Hot Chocolate keeps only the fields the client asked for and returns one response:

   ```json
   { "data": { "user": { "name": "John Doe", "email": "john@example.com",
     "orders": [ { "id": "101", "item": "Laptop", "total": 1200 }, { "id": "102", "item": "Mouse", "total": 25 } ] } } }
   ```

The reverse works the same way: `{ order(id: 103) { item user { name } } }` calls OrdersService first, then `OrderExtensions.GetUser` calls UsersService. Each field the client leaves out is never fetched, so asking for `user { name }` alone makes only one REST call.

## Flow 4: create an order through the gateway mutation

```graphql
mutation { createOrder(userId: 2, item: "Monitor", total: 300) { id item user { name } } }
```

1. The client sends the mutation to `POST http://localhost:4000/graphql`.
2. `Mutation.CreateOrder` calls `OrdersApi.CreateAsync`, which sends `POST /orders` to OrdersService.
3. OrdersService runs Flow 1: it checks the user with UsersService over REST and saves the order. The gateway does not validate the user itself; that rule belongs to OrdersService.
4. The new order comes back to the gateway. Because the mutation also asked for `user { name }`, the `OrderExtensions.GetUser` resolver calls `GET /users/2` on UsersService.
5. The client receives `{ "data": { "createOrder": { "id": "104", "item": "Monitor", "user": { "name": "Nimali Silva" } } } }`.

If OrdersService rejects the order (for example user 99), it returns `400` with code `USER_NOT_FOUND`. `OrdersApi` turns that into a `RequestRejectedException`, and `GraphQLErrorFilter` returns it to the client as a GraphQL error with `extensions.code = "USER_NOT_FOUND"`.

## Flow 5: REST calls through the gateway

The gateway also accepts plain REST under `/api`. Its controllers use the same `UsersApi` and `OrdersApi` clients as the GraphQL resolvers, so both styles return the same data; the difference is who decides the response shape.

| Client call | Gateway calls | Result |
| --- | --- | --- |
| `GET /api/users/1` | `GET /users/1` on UsersService | The user |
| `GET /api/users/1/with-orders` | `GET /users/1` and `GET /orders?userId=1`, in parallel | The user with their orders, fixed shape |
| `GET /api/orders/103` | `GET /orders/103` on OrdersService | The order |
| `POST /api/orders` | `POST /orders` on OrdersService, which checks the user | 201 with the new order |

`GET /api/users/1/with-orders` returns the same data as the Flow 3 query:

```json
{ "id": 1, "name": "John Doe", "email": "john@example.com",
  "orders": [ { "id": 101, "userId": 1, "item": "Laptop", "total": 1200 }, { "id": 102, "userId": 1, "item": "Mouse", "total": 25 } ] }
```

| | GraphQL (`POST /graphql`) | REST (`/api/*`) |
| --- | --- | --- |
| Response shape | Chosen by the client in the query | Fixed by the endpoint |
| Calls to the services | Only for the fields asked for; user first, then orders | Both services called in parallel |
| Errors | HTTP 200 with an `errors` array | HTTP status code with ProblemDetails |
| Caching | Hard, because requests are POST | Standard HTTP caching for GET |
| Best for | Screens that need different combinations of fields | Simple reads, writes and fixed views |

## Error handling flow

Controllers and services never build error responses themselves. They throw a typed exception, and one handler per service turns it into a response.

**In UsersService and OrdersService (REST)**

1. Code throws an `AppException` subclass, each carrying an HTTP status and a code.
2. `app.UseExceptionHandler()` catches it and calls `GlobalExceptionHandler`.
3. The handler logs it (warning for 4xx, error for 5xx) and writes a ProblemDetails body with `code` and `traceId`. Unknown exceptions become a 500 with a generic message, so internal details never leak.
4. Invalid request bodies never reach the controller: `[ApiController]` checks the attributes on `NewOrderRequest` and returns 400 with a message per field.

| Exception | Thrown by | Response |
| --- | --- | --- |
| `NotFoundException` | `UsersController`, `OrderService.GetById` | 404 `NOT_FOUND` |
| `UserNotFoundException` | `OrderService.CreateAsync` when the lookup returns null | 400 `USER_NOT_FOUND` |
| `DownstreamServiceException` | `UsersClient` when UsersService is unreachable, times out (5 s) or returns an error | 502 `DOWNSTREAM_UNAVAILABLE` |
| Any other exception | Anywhere | 500 `INTERNAL_ERROR` |

**In the gateway (GraphQL)**

1. `UsersApi` and `OrdersApi` turn HTTP failures into two exception types: a 400 from a service becomes `RequestRejectedException` (keeping the service's code), and anything else (unreachable, timeout, 5xx) becomes `DownstreamServiceException`.
2. Hot Chocolate catches exceptions thrown in resolvers and passes each error to `GraphQLErrorFilter`.
3. The filter sets the message and `extensions.code` (`USER_NOT_FOUND`, `BAD_REQUEST`, `DOWNSTREAM_UNAVAILABLE`, or `INTERNAL_ERROR` for anything unknown) and removes internal details.
4. The client still gets HTTP 200 with any data that did load, plus an `errors` array.

**In the gateway (REST, `/api/*`)**

The gateway's REST endpoints have their own `GlobalExceptionHandler`. The same two exception types become ProblemDetails responses: 400 with the service's code (for example `USER_NOT_FOUND`) or 502 `DOWNSTREAM_UNAVAILABLE`. An unknown user or order id becomes 404 `NOT_FOUND`.

Example: if UsersService is stopped and a client creates an order through the gateway, OrdersService returns 502 ("UsersService is unreachable"), and the gateway passes that on as a GraphQL error with code `DOWNSTREAM_UNAVAILABLE`. The failure is reported two hops away from where it happened.

## GraphQL depth, cost and timeout limits

GraphQL lets callers write any query, so both GraphQL servers (gateway and UsersService) check every query before running it. `GraphQLSetup` reads the limits from the `GraphQLSecurity` section of `appsettings.json`.

| Setting | Value | What happens |
| --- | --- | --- |
| `MaxExecutionDepth` | 5 | A query nested deeper than 5 levels is rejected before any resolver runs |
| `MaxFieldCost` | 1000 | A query whose computed field cost is higher is rejected |
| `MaxTypeCost` | 1000 | Same, counted by type |
| `ExecutionTimeoutSeconds` | 10 | A query still running after 10 seconds is cancelled |

Why depth matters here: `User.orders` and `Order.user` point at each other, so a client could write `user { orders { user { orders { ... } } } }` without end, and every level makes more REST calls. With the limit, depth 5 is allowed and depth 6 is rejected.

To see a query's cost, send it with the header `GraphQL-Cost: report`. To watch the cost limit reject a query, lower `MaxFieldCost` (for example to 50) and restart the gateway.

## Running and testing the project

1. Open `GraphQL POC.slnx` in Visual Studio, choose **Configure Startup Projects → Multiple startup projects**, and start `GraphQL POC`, `UsersService` and `OrdersService`. Or run `dotnet run --project UsersService`, `dotnet run --project OrdersService` and `dotnet run --project "GraphQL POC.csproj"` in three terminals.
2. Check each service is up: `http://localhost:4001/health`, `http://localhost:4002/health`, `http://localhost:4000/health`.
3. Open `GraphQL POC.http` and send the requests, or use Postman (GraphQL request type, URL `http://localhost:4000/graphql`).

| Requests in `GraphQL POC.http` | What they show |
| --- | --- |
| 1–4 | Order creation over REST and GraphQL lookups, valid and unknown user |
| 5–8 | REST errors: validation, not found, UsersService stopped (502) |
| 9–10 | UsersService called directly over REST and GraphQL |
| 11–13 | Client queries and a mutation through the gateway |
| 14–16 | GraphQL errors: unknown user, invalid input, OrdersService stopped |
| 17–20 | Depth limit (5 allowed, 6 rejected) and cost report |
| 21–26 | REST calls through the gateway: user, user with orders, order, create, errors |

**Status:** Flow 1, the REST error handling in both services, and the gateway's REST endpoints and clients have been run and pass. The GraphQL parts (UsersService `/graphql`, the gateway's GraphQL server, and the limits) are written but not yet compiled; the first build on a developer machine downloads Hot Chocolate from NuGet.
