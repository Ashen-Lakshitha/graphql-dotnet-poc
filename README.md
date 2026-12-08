# GraphQL POC: inter-service communication with REST (GraphQL)

```
Client --GraphQL--> Gateway (this project) :4000 --REST--> UsersService  :4001
                                                   \--REST--> OrdersService :4002

OrdersService :4002 --REST    (POST /orders)              --> UsersService :4001/users/{id}
OrdersService :4002 --GraphQL (POST /orders/graphql-demo) --> UsersService :4001/graphql
```

REST is the recommended default between services; the GraphQL endpoint is for demo.

## Run
Visual Studio: Configure Startup Projects -> Multiple -> start GraphQL POC, UsersService, OrdersService.
Or three terminals: `dotnet run --project UsersService`, `dotnet run --project OrdersService`,
`dotnet run --project "GraphQL POC.csproj"`. Then send the requests in `GraphQL POC.http`.

## Exception handling
- REST (UsersService, OrdersService): `Middleware/GlobalExceptionHandler` (IExceptionHandler) turns
  every exception into RFC 7807 ProblemDetails with a `code` and `traceId`.
  - `NotFoundException` -> 404 `NOT_FOUND`
  - `UserNotFoundException` -> 400 `USER_NOT_FOUND`
  - `DownstreamServiceException` -> 502 `DOWNSTREAM_UNAVAILABLE` (other service down, timed out, bad response)
  - request validation (DataAnnotations on `NewOrderRequest`) -> 400 with per-field `errors`
  - anything else -> 500 `INTERNAL_ERROR`, generic message, full exception logged
- HTTP clients have a timeout (`Downstream:TimeoutSeconds`, default 5) and wrap transport failures.
- GraphQL (gateway, UsersService): `GraphQL/GraphQLErrorFilter` (IErrorFilter) sets
  `extensions.code` (`USER_NOT_FOUND`, `BAD_REQUEST`, `DOWNSTREAM_UNAVAILABLE`, `INTERNAL_ERROR`) and hides
  internals. Exception details are included only in the Development environment.

## Depth and complexity limits (appsettings.json, section `GraphQLSecurity`)
| Setting | Default | Effect |
| --- | --- | --- |
| `MaxExecutionDepth` | 5 | Rejects queries nested deeper than this |
| `MaxFieldCost` | 1000 | Hot Chocolate cost analysis: max field cost per request |
| `MaxTypeCost` | 1000 | Max type cost per request |
| `ExecutionTimeoutSeconds` | 10 | Cancels long-running requests |

Configured in `GraphQL/GraphQLSetup.cs` in the gateway and in UsersService.
Send the header `GraphQL-Cost: report` to see a query's computed cost.
