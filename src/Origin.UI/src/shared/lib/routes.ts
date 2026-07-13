/**
 * Central route registry — the single source of truth for every path in the app.
 * Never hardcode a path string in a component or `<Link>`; reference these
 * constants so a route rename is a one-line change.
 */
export const AUTH_PATHS = {
  LOGIN: "/auth/login",
  FORGOT_PASSWORD: "/auth/forgot-password",
} as const;

export const APP_PATHS = {
  DASHBOARD: "/dashboard",

  TODOS: "/todos",
} as const;

export const DEFAULT_AUTHENTICATED_ROUTE = APP_PATHS.DASHBOARD;
