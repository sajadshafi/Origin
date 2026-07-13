# Architecture Guide

This document is the authoritative reference for how the template is structured and
the rules that keep it maintainable as it grows. It mirrors the backend's
Feature-Slice / vertical-slice philosophy on the frontend.

## 1. Principles

1. **Feature independence.** A feature owns its types, validation, API calls, hooks,
   components and pages. You can delete a feature folder and the rest of the app
   still compiles (after removing its routes/nav entry).
2. **One-directional dependencies.** `app → features → shared`. Nothing in `shared`
   knows a feature exists.
3. **Public barrels are contracts.** A feature's `index.ts` is its API surface.
   Cross-feature use goes through the barrel only.
4. **Thin components, fat hooks.** Components render; data and side effects live in
   `hooks/`. Server state is always TanStack Query.
5. **No hardcoded strings.** Routes come from `shared/lib/routes.ts`, permissions
   from each feature's `permissions/`, API paths from feature `api/` modules.

## 2. Layers

### `shared/` — infrastructure (the monorepo's `packages/*`)

| Folder | Responsibility |
|---|---|
| `api/` | Axios instance with refresh, `http` helpers, `ApiError`, query client, `createQueryKeys` |
| `auth/` | `AuthProvider`, context, guards (`AuthGuard`/`RoleGuard`/`PermissionGuard`), hooks, token storage, session API |
| `components/ui/` | Design-system primitives — no feature knowledge |
| `config/` | Zod-validated `env` |
| `hooks/` | Generic hooks (`useTableQueryState`, `useDebounce`, `useTheme`, `useQueryParams`) |
| `lib/` | `cn()`, formatters, the route registry |

**Rule:** `shared` must never import from `features` or `app`.

### `components/layout/` — the app shell

Sidebar, header, user menu, and the `ProtectedLayout` / `AuthLayout` wrappers. This
is *app-level* code (not `shared`), so it may import from features (e.g. the header
uses `useLogout`, the sidebar reads nav config that references feature permissions).

### `features/` — vertical slices

The domain. Each slice is self-contained; see §4.

### `app/` — composition root

`providers.tsx` (QueryClient + Auth + Toaster), `router.tsx` (stitches feature pages
into routes), and the 404 page. This is the only place features are combined.

### `mocks/` — MSW backend

A browser-side mock API (handlers + a seeded in-memory DB) so the app runs without a
server. Enabled by `VITE_ENABLE_MOCKS`.

## 3. The request lifecycle

```
Component
  └─ feature hook (useTodos / useCreateTodo …)               TanStack Query
       └─ feature api module (todosApi.list …)                typed functions
            └─ shared http helper (http.get …)               unwrap {data}, throw ApiError
                 └─ apiClient (Axios)                         attach bearer, 401→refresh→retry
                      └─ Backend  (or MSW mock)
```

Response contract:

- **Success:** `{ "message": string, "data": T }` → helpers return `T`.
- **Error:** `{ "title", "status", "detail", "errors" }` → normalized to `ApiError`
  with `statusCode`, `fieldErrors`, and helper getters (`isValidationError`, …).

## 4. Feature slice contract

```
features/<name>/
├── api/<name>.api.ts          # pure HTTP functions on top of shared `http`
├── hooks/                     # query/mutation hooks + `<name>-keys.ts` factory
├── components/                # feature-specific UI
├── pages/                     # route-level screens
├── types/<name>.types.ts      # domain types, payloads, list params
├── validation/<name>.schema.ts# Zod schemas (drive the forms)
├── permissions/               # PBAC codes (optional)
└── index.ts                   # public barrel — the only import surface
```

**Implementation order:** types → validation → api → hooks → components → pages →
routes/nav. Use `pnpm run create:feature` (see the [scripts table](../README.md) for
the npm/`--` argument caveat).

### Query keys

```ts
export const todoKeys = createQueryKeys("todos");
todoKeys.all           // ["todos"]
todoKeys.lists()       // ["todos","list"]
todoKeys.list(params)  // ["todos","list", params]
todoKeys.detail(id)    // ["todos","detail", id]
```

Mutations invalidate `todoKeys.lists()` and/or `setQueryData(todoKeys.detail(id))`.

### Cross-feature composition

`features/dashboard` needs a todo's completed/pending styling for its "recently
added" table. It imports **only** the public component:

```ts
import { TodoStatusBadge } from "@/features/todos";
```

It never imports `features/todos/components/...` or other internal files. If you
find yourself needing an internal, export it from the barrel instead.

## 5. Auth & authorization

- **Session restore:** `AuthProvider` calls `GET /auth/me` when a token cookie
  exists, and configures the Axios client's refresh/401 callbacks on mount.
- **Login:** `useLogin` persists tokens, pushes the user into context, and seeds the
  `/auth/me` cache so there's no extra round trip.
- **Silent refresh:** a 401 on a protected call triggers a single `/auth/refresh`;
  queued requests replay with the new token. A failed refresh clears the session.
- **Route protection:** `<AuthGuard>` wraps `ProtectedLayout`; unauthenticated users
  are redirected to `/auth/login?redirect=…`.
- **UI gating:** `<PermissionGuard>` / `<RoleGuard>` and the `useHasPermission` /
  `useHasRole` hooks. Never inline role checks.

## 6. List pages & URL state

`useTableQueryState` is the single source of truth for a listing page:

```ts
const table = useTableQueryState({
  defaultSort: { field: "createdAt", direction: "desc" },
  filterKeys: ["category", "status"],
});
// table.apiParams → { page, limit, searchText, sortBy, sortDirection, ...filters }
```

Everything lives in the URL. The only local `useState` on such a page is genuinely
ephemeral UI (dialog open flags, the debounced search buffer).

## 7. Styling

Tailwind CSS v4, tokens defined once in `src/styles/globals.css` using OKLCH.
Dark mode toggles the `.dark` class on `<html>`. One gradient budget per app,
reserved for the brand areas (sidebar header, auth panel).

## 8. Adding a real backend

The mock backend and the real `Origin.API` client share one contract exactly - `shared/api`'s
wire types (`PagedResult<T>` = `items/page/pageSize/totalCount/totalPages`, `AuthTokens` =
`accessToken/refreshToken/accessTokenExpiration/refreshTokenExpiration`, no success envelope)
and `shared/auth`'s `AuthUser` (`firstName`/`lastName`, no `permissions` - the backend
authorizes by role only) match `Origin.API`'s actual responses. This was verified against a
live `dotnet run --project aspire/Origin.AppHost` run (register → login → `/auth/me` →
Todo CRUD → 401/400/204 error paths), not just read off the C# source. See the README
section "Swapping the mock backend for the real `Origin.API`". Switching is config only -
no feature code changes.

If you replace `Origin.API` with a different backend, re-verify every field name and the
envelope/error shape against your actual API - see the README section's closing note.
