# Authorization policies, CORS, password policy, and refresh-token rotation

## What changed

- **Role-based authorization policies.** `Origin.Infrastructure.Authentication.PolicyNames`
  defines four policies (`RequireSuperAdmin`, `RequireAdmin`, `RequireSupplier`,
  `RequireUser`), registered via `AddAuthorizationBuilder()` in
  `Origin.Infrastructure.DependencyInjection.AddInfrastructure`. `RequireUser` accepts any
  of Origin's four roles (`SuperAdmin`/`Admin`/`Supplier`/`User`); `RequireAdmin` accepts
  `SuperAdmin`/`Admin`; `RequireSupplier` additionally accepts `Supplier`. Products/Suppliers
  create/update/delete now require `RequireAdmin`; every read endpoint and the
  authenticated Auth endpoints (`GetCurrentUser`/`ValidateToken`/`Logout`) require
  `RequireUser`. `RequireSupplier`/`RequireSuperAdmin` are defined but not yet wired to any
  endpoint - available for future supplier-facing or super-admin-only operations.
- `RegisterUserHandler` now assigns the baseline `Roles.User` role to every self-registered
  account (`userManager.AddToRoleAsync(user, Roles.User)`) - without this, nobody could ever
  satisfy `RequireUser` and the whole API would 403 for everyone.
- `IdentitySeeder.SeedRolesAsync` now runs in every environment (`Program.cs`), not just
  `Development` - the policies above depend on the four roles existing in the database, and
  role seeding is idempotent/cheap enough to run on every startup.
- **CORS.** `Origin.API.DependencyInjection.OriginCorsServiceCollectionExtensions.AddOriginCors`
  restricts browser access to the origins listed in `Cors:AllowedOrigins`
  (`appsettings.json`), defaulting to `http://localhost:3000` (Origin.UI's Aspire-orchestrated
  Vite dev server port). Wired via `app.UseCors(...)` in `Program.cs`, before
  `UseAuthentication`/`UseAuthorization`.
- **Password policy.** `RequiredLength` raised from 6 to 8, `RequireNonAlphanumeric` turned
  on (`Origin.Infrastructure.DependencyInjection`).
- **Login now goes through `SignInManager.CheckPasswordSignInAsync(..., lockoutOnFailure: true)`**
  instead of `UserManager.CheckPasswordAsync` - failed attempts now increment
  `AccessFailedCount` and trip Identity's existing lockout policy (5 attempts / 15 minutes,
  already configured but previously dead code since nothing used the lockout-aware check).
  A locked-out login now returns `Auth.AccountLockedOut` (403) instead of the generic
  invalid-credentials error.
- **JWT secret** moved out of `appsettings.json` (now blank there) into `dotnet user-secrets`
  for local development (`UserSecretsId` added to `Origin.API.csproj`); a real deployment
  must supply `Jwt:Secret` via its own secret store (environment variable, Key Vault, etc.).
  `AddInfrastructure` now binds `JwtOptions` once via `AddOptions<JwtOptions>().Bind(...)`
  with `.Validate(...).ValidateOnStart()`, failing startup immediately if `Jwt:Secret` is
  missing/shorter than 32 bytes (256 bits) or `Jwt:Issuer`/`Jwt:Audience` are empty - instead
  of silently signing tokens with an empty/weak key. The JWT bearer's
  `TokenValidationParameters` are now built from that same `IOptions<JwtOptions>` via
  `AddOptions<JwtBearerOptions>(...).Configure<IOptions<JwtOptions>>(...)`, removing a second,
  independent manual `configuration.GetSection(...).Bind(...)` call that could drift from the
  first.
- **Refresh-token rotation + reuse detection.** `ApplicationUser` gained one nullable column,
  `CurrentRefreshTokenId` (Guid?). `AuthService.GenerateRefreshTokenAsync` embeds a new random
  token id in the protected ticket's `AuthenticationProperties.Items` and immediately persists
  it as the user's `CurrentRefreshTokenId` - so only the most-recently-issued refresh token is
  ever valid. `ValidateRefreshTokenAsync` rejects any token whose embedded id doesn't match the
  user's current one and, on mismatch, rotates the security stamp and clears
  `CurrentRefreshTokenId` (revoking every outstanding session) - since a rotated-out token
  being presented again is either token replay or a bug, and there is no way to tell which
  which party (the caller or a legitimate later holder) is the attacker, so both are logged out.
  `LogoutHandler` also clears `CurrentRefreshTokenId` in addition to rotating the security
  stamp. Migration: `20260711104659_AddRefreshTokenRotation`.

## Why

The prior state had no role checks anywhere (`.RequireAuthorization()` with no policy meant
"any authenticated user, any role, can do anything," including deleting products/suppliers),
no CORS configuration (any origin could call the API from a browser), a 6-character password
minimum, a JWT secret committed as a placeholder string in `appsettings.json` with no
minimum-length enforcement, `Login` bypassing Identity's own lockout protection by calling
`UserManager.CheckPasswordAsync` directly, and a refresh-token scheme where a leaked token
stayed valid for its full 7-day window with no way to detect or react to reuse.

## How to apply / notes for future changes

- `CurrentRefreshTokenId` is **one column on the existing `users` table**, not a new
  refresh-token table - the "do not reintroduce a refresh-token database table" rule
  elsewhere in this file still holds; there is still no per-token row, no token history, and
  no explicit revocation list. Only "what is the single currently-valid token id for this
  user" is tracked, which is enough for rotation + reuse-triggered revocation without
  reintroducing the per-token bookkeeping the original design deliberately avoided.
- Never hardcode a role string (`"Admin"`) or policy string (`"RequireAdmin"`) on an
  endpoint/controller action - reference `Origin.Infrastructure.Identity.Roles` and
  `Origin.Infrastructure.Authentication.PolicyNames` instead.
- If a new feature needs a new role/policy combination, add the role to `Roles.Default` and
  a corresponding policy to `PolicyNames` + the `AddAuthorizationBuilder()` chain in
  `AddInfrastructure`, rather than composing ad hoc `RequireRole(...)` calls per endpoint.
- If `Origin.UI`'s dev port or a deployed frontend's origin changes, update
  `Cors:AllowedOrigins` in `appsettings.json` (or the environment's own configuration) -
  do not switch to `AllowAnyOrigin()`.
