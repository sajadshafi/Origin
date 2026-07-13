import { LayoutDashboard, ListTodo, type LucideIcon } from "lucide-react";
import { APP_PATHS } from "@/shared/lib/routes";
import type { PermissionCode } from "@/shared/auth";

export interface NavItem {
  label: string;
  to: string;
  icon: LucideIcon;
  /** When set, the item only renders if the user holds one of these permissions. */
  permissions?: PermissionCode[];
}

/**
 * Sidebar navigation. Add a feature's entry here when you add its routes.
 *
 * No `permissions` on the Todos entry: the real backend gates every Todo endpoint on
 * `PolicyNames.RequireUser` only (any authenticated user), not a granular permission
 * code, so gating the nav item on one would hide it from every real user. Use
 * `permissions` here only for a nav entry whose backend route actually enforces a
 * matching permission code.
 */
export const NAV_ITEMS: NavItem[] = [
  { label: "Dashboard", to: APP_PATHS.DASHBOARD, icon: LayoutDashboard },
  { label: "Todos", to: APP_PATHS.TODOS, icon: ListTodo },
];
