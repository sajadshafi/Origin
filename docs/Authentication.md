# Authentication

Origin ships with a complete, working authentication system: ASP.NET Core Identity, JWT
access tokens, Data Protection-backed refresh tokens with rotation and reuse detection, and
role-based authorization policies.

## Endpoints

| Endpoint | Method | Auth required |
|---|---|---|
| `/api/v1/auth/register` | POST | No |
| `/api/v1/auth/login` | POST | No |
| `/api/v1/auth/refresh` | POST | No (presents a refresh token instead) |
| `/api/v1/auth/logout` | POST | Yes |
| `/api/v1/auth/validate` | POST | Yes |
| `/api/v1/auth/me` | GET | Yes |

## Access tokens

Standard signed JWTs (`AuthService.GenerateAccessTokenAsync`), including the user's current
roles as `ClaimTypes.Role` claims, signed with `Jwt:Secret` and a default 15-minute expiry
(`Jwt:ExpiryMinutes`).

## Refresh tokens: rotation + reuse detection

Refresh tokens are **not** stored in their own table. `GenerateRefreshTokenAsync` protects a
`ClaimsPrincipal` + `AuthenticationProperties` into an `AuthenticationTicket` via ASP.NET
Core Data Protection, and embeds a fresh random token id that is also written to
`ApplicationUser.CurrentRefreshTokenId` - the one extra column this approach needs.

- Only the **most recently issued** refresh token is ever valid (rotation): every
  `/auth/refresh` call issues a brand-new access + refresh token pair and immediately
  invalidates the one just used.
- If an **already-rotated** (or forged) refresh token is presented,
  `ValidateRefreshTokenAsync` rejects it *and* rotates the user's security stamp and clears
  `CurrentRefreshTokenId` - revoking every outstanding session for that user, since a
  rotated-out token being replayed is a sign of token theft and there's no way to tell which
  party is legitimate.
- `Logout` clears `CurrentRefreshTokenId` and rotates the security stamp, so every
  outstanding refresh token is immediately invalidated. Access tokens remain valid until
  they expire naturally (they're stateless JWTs).

## Login and lockout

`Login` calls `SignInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true)`
(not `UserManager.CheckPasswordAsync` directly), so failed attempts count toward Identity's
lockout policy: **5 failed attempts locks the account for 15 minutes**
(`Origin.Infrastructure.DependencyInjection`). A locked-out login returns
`Auth.AccountLockedOut` (403), not the generic invalid-credentials error.

## Password policy

Minimum 8 characters, requires uppercase, lowercase, digit, and a non-alphanumeric
character (`AddInfrastructure`'s `IdentityOptions.Password`).

## Roles and authorization policies

Four roles are seeded on every startup (`IdentitySeeder.SeedRolesAsync`, run unconditionally
in `Program.cs` so the policies below always have something to check against):

- `SuperAdmin`
- `Admin`
- `Manager`
- `User` (assigned automatically to every self-registered account)

Four authorization policies (`Origin.Infrastructure.Authentication.PolicyNames`), registered
via `AddAuthorizationBuilder()`:

| Policy | Accepts roles |
|---|---|
| `RequireSuperAdmin` | `SuperAdmin` |
| `RequireAdmin` | `SuperAdmin`, `Admin` |
| `RequireManager` | `SuperAdmin`, `Admin`, `Manager` |
| `RequireUser` | `SuperAdmin`, `Admin`, `Manager`, `User` |

Every endpoint/controller action uses `.RequireAuthorization(PolicyNames.X)` /
`[Authorize(Policy = PolicyNames.X)]` - never a bare `[Authorize]` with no policy, and never
a hardcoded role string. The sample Todo feature's every operation requires only
`RequireUser` (any authenticated account) - there's no admin-only concept for a personal
to-do list. `RequireManager`/`RequireSuperAdmin` are defined and ready for a feature of
yours that needs a stricter tier.

## Configuring the JWT secret

`Jwt:Secret` is never committed - it's blank in `appsettings.json`. Set it locally via:

```bash
dotnet user-secrets set "Jwt:Secret" "<a long random value, at least 32 bytes>" --project src/Origin.API
```

`AddInfrastructure` validates `Jwt:Secret`/`Issuer`/`Audience` on startup and **fails fast**
if the secret is missing or shorter than 32 bytes (256 bits) - this is intentional; do not
weaken it.

## CORS

Browser access is restricted to the origins listed in `Cors:AllowedOrigins`
(`appsettings.json`), defaulting to `Origin.UI`'s Aspire-orchestrated dev server at
`http://localhost:3000`. Update this list (never switch to `AllowAnyOrigin()`) if you deploy
a different frontend origin.
