/**
 * Role constants matching `Origin.Infrastructure.Identity.Roles` exactly - including the
 * space in "Super Admin" (that's the real seeded role name, not a display label).
 */
export const UserRole = {
  SuperAdmin: "Super Admin",
  Admin: "Admin",
  Manager: "Manager",
  User: "User",
} as const;

export type UserRole = (typeof UserRole)[keyof typeof UserRole];

/**
 * A permission code is a free-form string a backend could grant per-user for
 * fine-grained UI gating (`PermissionGuard`/`useHasPermission`). The real `Origin.API`
 * backend doesn't have this concept - it authorizes by role only (see
 * `Origin.Infrastructure.Authentication.PolicyNames`) - so `AuthUser.permissions` is
 * always empty against the real API today. Keep using `RoleGuard`/roles for anything
 * that must reflect real backend enforcement; this stays here as ready-to-use
 * infrastructure for a backend that adds permission codes later.
 */
export type PermissionCode = string;

/** The authenticated user, as returned by `GET /auth/me` (`GetCurrentUserResponse`). */
export interface AuthUser {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  avatarUrl?: string;
  roles: UserRole[];
  /** Always empty against the real backend today - see the doc comment above. */
  permissions?: PermissionCode[];
}
