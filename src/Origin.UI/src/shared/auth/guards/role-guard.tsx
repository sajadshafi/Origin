import type { ReactNode } from "react";
import { useHasAnyRole } from "../hooks/use-role";
import type { UserRole } from "../types";

interface RoleGuardProps {
  roles: UserRole[];
  children: ReactNode;
  /** Rendered when the user lacks all listed roles. Defaults to nothing. */
  fallback?: ReactNode;
}

/** Renders `children` only if the user has at least one of the listed roles. */
export function RoleGuard({ roles, children, fallback = null }: RoleGuardProps) {
  const allowed = useHasAnyRole(...roles);
  return <>{allowed ? children : fallback}</>;
}
