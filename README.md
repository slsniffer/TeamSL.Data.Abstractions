# TeamSL.Data.Abstractions
Simple and light-weight library based on Repository and Specification patterns to implement basic CRUD operations and make you repositories more generic.

Main features:
- Load a single entity by Id (`ById` specification, any key type)
- Find all entities
- Count entities
- Find entities using specification pattern
- Fetching strategies to include related entities
- Ordering (chainable: `x.Asc(a).Desc(b)`)
- Existence checks
- Unit of work: add / update / remove, saved together in one transaction

## Entity Framework
Implementation Repository pattern for Entity Framework.

```csharp
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
builder.Services.AddEfDataRepositories<AppDbContext>();
```

`AddEfDataRepositories<TContext>()` registers `IReadRepository<>`, `IUnitOfWork` and an `IContextProvider` for `TContext`, all scoped, so everything in a request shares one DbContext.
Services you registered yourself beforehand (e.g. a custom `IContextProvider`) are kept.

#### Several DbContexts (e.g. one per schema)
Call `AddEfDataRepositories` once per context. Each `IReadRepository<T>` uses the context that maps `T`, and `IUnitOfWork` stages each record on its entity's context.
An entity type must be mapped by exactly one of the registered contexts.

```csharp
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));       // dbo
builder.Services.AddDbContext<WarehouseDbContext>(o => o.UseSqlServer(connectionString)); // wdb: HasDefaultSchema("wdb")
builder.Services.AddEfDataRepositories<AppDbContext>();
builder.Services.AddEfDataRepositories<WarehouseDbContext>();
```

`SaveChanges` saves each context in turn, each in its own transaction (not atomic across contexts).

- `IReadRepository<T>` queries. It always tracks the records it returns, so loading a record, changing it and calling `IUnitOfWork.SaveChanges` persists the change.
- `IUnitOfWork` writes. `Add` / `Update` / `Remove` only stage changes; `SaveChanges` commits everything staged in the scope in one transaction.
  `Update` is only needed for detached records (e.g. built from a DTO).

## Examples

#### Load entity by Id
`var user = await _userRepository.Find(new ById<User, long>(userId), cancellationToken);`  
`var invoice = await _invoiceRepository.Find(new ById<Invoice, InvoiceId>(invoiceId), cancellationToken);` // strongly typed id; `Id` may be get-only

#### Load entity by PublicId
A public record has an internal `Id` and a separate `PublicId` that is safe to expose. It is independent of `IRecord<TKey>`: a record with both an internal Id and a PublicId implements both interfaces.

| Interface | Id | PublicId |
|---|---|---|
| `IPublicRecord<TPublicKey>` | — | `TPublicKey` |

```csharp
public class User : IRecord<long>, IPublicRecord<Guid> { ... }           // long Id, Guid PublicId
public class Article : IRecord<long>, IPublicRecord<string> { ... }      // long Id, string PublicId (slug)
public class Order : IRecord<Guid>, IPublicRecord<Guid> { ... }          // Guid Id, Guid PublicId
```

`var user = await _userRepository.Find(new ByPublicId<User, Guid>(publicId), cancellationToken);`  
`var article = await _articleRepository.Find(new ByPublicId<Article, string>(slug), cancellationToken);`  
`var order = await _orderRepository.Find(new ByPublicId<Order, Guid>(publicId), cancellationToken);`

#### Find entity
`var user = await _userRepository.Find(new GetUserByEmailSpecification(userEmail), cancellationToken);`

#### Load entity with related entity
`var user = await _userRepository.Find(new ById<User, long>(userId), new UserWithTransactionsFetchStrategy(), cancellationToken);`

#### Find entities and sort
`var users = await _userRepository.FindAll(x => x.Asc(u => u.LastName).Desc(u => u.CreatedDate), cancellationToken);`

#### Check existence
`var taken = await _userRepository.Exists(new GetUserByEmailSpecification(userEmail), cancellationToken);`

#### Save changes
```csharp
_unitOfWork.Add(user);
_unitOfWork.Add(order);
await _unitOfWork.SaveChanges(ct);      // one transaction

var existing = await _users.Find(new ById<User, long>(id), ct);
existing!.Email = newEmail;             // tracked: no Update call needed
await _unitOfWork.SaveChanges(ct);

_unitOfWork.Remove(existing);
await _unitOfWork.SaveChanges(ct);
```
