import type { PermissionCode } from "../types";
import { useAuth } from "./use-auth";

/** True when the user holds EVERY listed permission. */
export function useHasPermission(...codes: PermissionCode[]): boolean {
  const { user } = useAuth();
  if (!user) return false;
  return codes.every((code) => (user.permissions ?? []).includes(code));
}

/** True when the user holds AT LEAST ONE listed permission. */
export function useHasAnyPermission(...codes: PermissionCode[]): boolean {
  const { user } = useAuth();
  if (!user) return false;
  return codes.some((code) => (user.permissions ?? []).includes(code));
}
