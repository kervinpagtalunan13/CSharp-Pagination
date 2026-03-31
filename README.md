# Pagination Extension for IQueryable<T>

Lightweight library that adds an extension for paging, sorting and searching over `IQueryable<T>` sequences. Designed for use with Entity Framework or any LINQ provider that supports `IQueryable` expressions.

## Features

- Chainable extension method `Paginate` to apply ordering, searching and paging in a single call.
- Multi-column ordering with stable `OrderBy` / `ThenBy` generation using expression trees.
- Case-insensitive substring search across multiple properties.
- Works with non-string properties by calling `ToString()` before searching.

## Requirements

- .NET 10
- C# 14

## Files / Types

- `Extensions/PaginationExtension.cs` — main extension implementation. Exposes `Paginate<T>` and internal helpers.
- `Models/PaginationRequestModel.cs` — request model (expected by `Paginate`) containing page number, page size, order columns, search string, etc.
- `Models/PaginationResponseModel.cs` — response model used for returning paged results (if present in your project).
- `Enums/SortDirection.cs` — enum used to specify ascending or descending order.

## Usage

1. Create and populate a `PaginationRequestModel`:

```csharp
var request = new PaginationRequestModel
{
    PageNumber = 1,
    PageSize = 20,
    OrderList = new List<string> { "LastName", "FirstName" },
    SortDirection = SortDirection.ASC,
    SearchString = "smith",
    SearchColumns = new List<string> { "FirstName", "LastName", "Email" }
};
```

2. Apply pagination to an `IQueryable<T>` (for example from EF Core `DbSet<T>`):

```csharp   
var pagedQuery = dbContext.Users.AsQueryable().Paginate(request);
var items = await pagedQuery.ToListAsync();
```

If your API returns a `PaginationResponseModel`, populate it using the `items` along with the total count (for example by calling `.CountAsync()` on the un-paged query).

## Notes & Limitations

- Property names in `OrderList` and `SearchColumns` are matched case-insensitively against public instance properties of `T`.
- If a property listed for ordering or searching doesn't exist it will be ignored.
- For non-string properties used in search, the code calls `ToString()`; make sure the string representation is appropriate for search semantics.
- `Paginate` uses `Skip` and `Take` for paging; ensure your LINQ provider translates these correctly (EF Core does).

## Contributing

Open pull requests for bug fixes or improvements. Keep changes small and include tests where appropriate.

## License

See your repository license or add one. If none exists, choose an appropriate license for your project (MIT, Apache-2.0, etc.).
