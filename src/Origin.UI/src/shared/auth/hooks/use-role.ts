import type { UserRole } from "../types";
import { useAuth } from "./use-auth";

/** True when the user has EVERY listed role. */
export function useHasRole(...roles: UserRole[]): boolean {
  const { user } = useAuth();
  if (!user) return false;
  return roles.every((role) => user.roles.includes(role));
}

/** True when the user has AT LEAST ONE listed role. */
export function useHasAnyRole(...roles: UserRole[]): boolean {
  const { user } = useAuth();
  if (!user) return false;
  return roles.some((role) => user.roles.includes(role));
}
