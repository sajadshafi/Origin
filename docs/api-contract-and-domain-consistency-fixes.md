# API contract and domain-layer consistency fixes

## What changed

- **Pagination envelope.** `Origin.SharedKernel.Pagination.PagedResponse<T>` (`Items`,
  `Page`, `PageSize`, `TotalCount`, computed `TotalPages`) and
  `Origin.SharedKernel.Pagination.PaginationDefaults` (`DefaultPage` = 1,
  `DefaultPageSize` = 10, `MaxPageSize` = 100, `NormalizePage`/`NormalizePageSize`) are new.
  `GetProductsHandler`/`GetSuppliersHandler` both now return
  `Result<PagedResponse<TResponse>>` instead of a bare `List<TResponse>`, both clamp
  `PageSize` to 100 via `PaginationDefaults`, and both now `OrderBy` before `Skip`/`Take`
  (`GetProductsHandler` previously had no `OrderBy` at all, making its pagination
  non-deterministic under concurrent writes).
- **Suppliers 201 Created.** `SuppliersController.CreateAsync` now returns `201 Created`
  with a `Location` header via `result.ToActionResult(createdLocation)` - see
  `sharedkernel-framework-boundary.md` for the `MvcResultExtensions` change that enabled this.
- **Suppliers update contract.** `SuppliersController.UpdateAsync` now takes a route-only
  `UpdateSupplierBody` (no `Id` field) instead of a full `UpdateSupplierRequest` with a
  manually cross-checked `Id`, matching how `UpdateProductEndpoint` already separated
  `UpdateProductBody` (no `Id`) from the route's `{id:guid}` - the id now lives exactly once,
  in the route, for both features.
- **`Product.Rename`** now truncates to `ProductConstants.MaxNameLength` the same way
  `Product.Create` always did - previously a rename (unlike a create) could produce a name
  longer than the column allows.
- **`Product.Update(name, description, price)`** is new, mirroring
  `Supplier.Update(SupplierDefinition)` - it validates name and price *before* mutating
  anything, then applies name/description/price together. `UpdateProductHandler` now calls
  this instead of calling `Rename` then `ChangePrice` separately and never touching
  `Description` at all (the previous handler silently dropped `Description` on every
  update - now fixed). The first version of `Product.Update` written during this pass called
  `Rename` before checking price, which left `Name` mutated even when the price check failed
  afterward - caught by `Update_WithInvalidPrice_ReturnsFailureAndDoesNotChangeName`,
  fixed by validating both fields up front before applying either.
- **`Supplier.Create`/`Supplier.Update`** now enforce `SupplierConstants.MaxEmailLength`,
  `MaxPhoneLength`, and `MaxWebsiteLength` (previously declared but never checked, so an
  overlong email/phone/website could exceed the database column). New errors:
  `SupplierErrors.EmailTooLong`, `PhoneTooLong`, `WebsiteTooLong`. Both methods now share one
  private `Validate(SupplierDefinition)` instead of duplicating the same checks twice.
- **`Product.Create`/`Supplier.Create`/`Supplier.Update`** now guard against a null
  `definition` argument via `Origin.SharedKernel.Guards.GuardExtensions.ThrowIfNull` (throws
  `ArgumentNullException`) rather than letting a `NullReferenceException` happen a few lines
  later - this is deliberately exception-based (not `Result.Failure`) because a null
  `definition` is a programmer error in our own calling code, not a validation failure of
  client-supplied field values; every field-level check remains `Result`-based since those
  values originate from client input.

## Why

These were flagged in a full-project review: the `Product.Rename` truncation gap and the
dropped `Description` field were real data-loss bugs; the missing `OrderBy` on
`GetProductsHandler` was a correctness bug (nondeterministic pagination); the Suppliers
201/update-body inconsistencies were unintentional divergence from the Products feature that
otherwise deliberately mirrors it (see "Presentation layer is swappable" below); and the
unused `SupplierConstants` length fields were dead validation that let overlong values reach
the database.

## How to apply / notes for future changes

- Any new paginated list endpoint should return `PagedResponse<T>` via
  `PaginationDefaults.NormalizePage`/`NormalizePageSize`, not a bare list - clients need
  `TotalCount`/`TotalPages` to build pagination UI, and an un-clamped `PageSize` is a
  DoS vector via an unbounded `Take()`.
- Any new `{Operation}.Endpoint.cs`/controller action whose route already carries `{id:guid}`
  should never also require that same id inside the request body - follow
  `UpdateProductBody`/`UpdateSupplierBody`'s pattern of a body record without `Id`, assembled
  into the full request inside the endpoint/action.
- When a Domain aggregate gains a new string field with a `Max*Length` constant, the
  factory/update method must both truncate (if silently clamping is acceptable, as with
  `Name`/`Address`/`Description`) or reject (if truncation would corrupt the value, as with
  `Email`/`Phone`/`Website`) - declaring the constant without applying it anywhere is the
  exact bug this pass fixed.
