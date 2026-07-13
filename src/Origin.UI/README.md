# Origin — React Feature-Slice Architecture Template

An enterprise-grade **React + Vite + TypeScript** starter organised around
**Feature-Slice Architecture (FSA)**. Every domain feature is a self-contained
vertical slice; shared infrastructure is small, explicit, and dependency-directed.

It ships with a working auth flow (login, session restore, silent token refresh),
a full CRUD **Todos** feature that mirrors the backend's actual `Todo` contract, a
dashboard, and an **in-browser mock backend (MSW)** so the whole app runs
end-to-end with zero backend setup.

---

## Quick start

```bash
pnpm install
cp .env.example .env      # already present; edit if needed
pnpm run dev                  # http://localhost:3000
```

The commands on this page use whichever package manager this project was generated with
(`dotnet new origin`'s package-manager choice) - `Origin.AppHost`'s `AppHost.cs` runs the
frontend with the same one.

Sign in with the seeded demo account:

```
Email:    admin@origin.dev
Password: Password1!
```

The mock backend (MSW) runs entirely in the browser — no server required.
Set `VITE_ENABLE_MOCKS=false` in `.env` to point the Axios client at a real API
(`VITE_API_URL`).

### Scripts

| Command | What it does |
|---|---|
| `pnpm run dev` | Start Vite dev server on port 3000 |
| `pnpm run build` | Type-check (`tsc -b`) + production build |
| `pnpm run preview` | Serve the production build |
| `pnpm run lint` | ESLint over the whole app |
| `pnpm run check-types` | Type-check without emitting |
| `pnpm run format` | Prettier write |
| `pnpm run create:feature` | Scaffold a new feature slice - pass the feature name as an extra argument (with npm, put `--` before it), e.g. `pnpm run create:feature orders` |

---

## Architecture at a glance

```
src/
├── app/                 # Composition root: providers, router, 404
├── main.tsx             # Boot (starts MSW when mocks are enabled)
│
├── shared/              # Reusable infrastructure
│   ├── api/             # Axios client (+refresh), http helpers, query client & keys, ApiError
│   ├── auth/             # AuthProvider, guards, hooks, token storage, session API
│   ├── components/ui/   # Design-system primitives (Button, Input, DataTable, Modal, …)
│   ├── config/          # Validated env
│   ├── hooks/            # useTableQueryState, useDebounce, useTheme, …
│   └── lib/              # cn(), formatters, route registry
│
├── components/layout/   # App shell (sidebar, header, protected/auth layouts) — app-level, may use features
│
├── features/            # Vertical slices — the heart of FSA
│   ├── auth/
│   ├── dashboard/
│   └── todos/
│
└── mocks/               # MSW mock backend (handlers + seeded in-memory DB)
```

### Dependency rules (enforced by convention)

```
app  →  features  →  shared
```

- **`shared/` never imports from `features/`.** It is the stable foundation.
- **A feature never reaches into another feature's internals** — only its
  `index.ts` barrel. Example: `features/dashboard` reads `TodoStatusBadge` via
  `import { TodoStatusBadge } from "@/features/todos"`.
- **The app layer** (`src/app`, `src/components/layout`) is the only place allowed
  to stitch features together (routing, sidebar).

---

## Anatomy of a feature slice

Every feature follows the same shape (see `features/todos/`):

```
features/todos/
├── api/todos.api.ts             # Pure HTTP functions built on shared `http`
├── hooks/                       # react-query queries + mutations + key factory
│   ├── todo-keys.ts
│   ├── use-todos.ts             # list (paged, keepPreviousData)
│   └── use-todo-mutations.ts    # create / update / delete + cache invalidation
├── components/                  # Feature UI (form modal, status badge, delete dialog)
├── pages/                       # Route-level screens (list)
├── types/todos.types.ts         # Domain types + payloads + list params
├── validation/todos.schema.ts   # Zod schema (single source of truth for forms)
├── permissions/                 # PBAC codes used by guards & nav
└── index.ts                     # Public barrel — the ONLY entry point for outsiders
```

**Build order for a new feature:** types → validation → api → hooks → components →
pages → wire routes. Run `pnpm create:feature <name>` to scaffold all of it.

---

## Key mechanics

### HTTP + token refresh (`shared/api`)

- A single Axios instance (`client.ts`) attaches the bearer token and handles a
  **one-shot 401 → refresh → retry** flow. Concurrent 401s are queued so only one
  refresh fires; if it fails, the session is cleared and the guard redirects to login.
- `http.ts` wraps the instance with typed `get/post/put/patch/del` helpers that
  **unwrap the `{ message, data }` envelope** and **normalize every failure into an
  `ApiError`** — feature code never touches Axios or branches on `isAxiosError`.
- The auth layer wires token storage into the client via `configureApiClient()` on
  mount, so the transport stays decoupled from where tokens live.

### Data fetching

- **All server state is TanStack Query.** No `useState + useEffect` fetching.
- Query keys come from a namespaced `createQueryKeys("todos")` factory —
  invalidation is typo-proof.
- Mutations live in `hooks/`, never inline in components, and invalidate related
  keys in `onSuccess`.

### List pages own their state in the URL

`useTableQueryState` keeps **pagination, search, sort and filters in the query
string** (`?page=2&sortBy=title&sortDirection=desc&status=pending`). Views are
shareable and back-button friendly, and `apiParams` maps 1:1 onto the backend
`ListQueryParams`.

### Forms

`react-hook-form` + `zodResolver`, schema in `validation/`. Server validation
errors map back onto fields via `ApiError.toFieldErrors()`.

### Auth & authorization

- `AuthProvider` restores the session from the token cookie via `GET /auth/me`.
- Route protection: `<AuthGuard>` wraps the protected layout.
- Fine-grained UI gating: `<PermissionGuard permissions={[...]}>` and
  `<RoleGuard roles={[...]}>` — never inline `user.roles.includes(...)`.

### Theming

Tailwind CSS v4 with OKLCH design tokens in `src/styles/globals.css`. Light/dark
via the `.dark` class on `<html>`; toggle persists to `localStorage`.

---

## Swapping the mock backend for the real `Origin.API`

`shared/api/types.ts`'s wire types (`PagedResult<T>`, `AuthTokens`) and `shared/auth/types.ts`'s
`AuthUser` already match the real `Origin.API` backend exactly - verified against a live
run (`dotnet run --project aspire/Origin.AppHost`), not just read off the source. There is
**no success envelope** - a 200/201 response body IS the value, not `{ message, data }` -
and every auth/Todo endpoint shape (including the exact field names on `PagedResponse<T>`,
`LoginResponse`, `GetCurrentUserResponse`) is already reflected in the TypeScript types.

1. Set `VITE_ENABLE_MOCKS=false` and `VITE_API_URL=http://localhost:<port>/api/v1` in
   `.env` (the `/api/v1` prefix is required - the backend's routes all live under it).
   Running via `dotnet run --project aspire/Origin.AppHost` sets this automatically.
2. That's it for this template's own backend - no feature code changes.

If you swap in a **different** backend instead, re-verify: whether it uses a success
envelope (this one doesn't), its error shape (`errors.ts` expects RFC-7807-ish
`title`/`detail`/`errors`), and every field name in `shared/api/types.ts` /
`shared/auth/types.ts` against your actual API - don't assume they still match once the
backend changes.

---

## Further reading

- [`docs/architecture.md`](docs/architecture.md) — the full architecture guide.
