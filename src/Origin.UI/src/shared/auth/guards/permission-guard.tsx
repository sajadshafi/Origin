import type { ReactNode } from "react";
import { useHasAnyPermission } from "../hooks/use-permission";
import type { PermissionCode } from "../types";

interface PermissionGuardProps {
  permissions: PermissionCode[];
  children: ReactNode;
  /** Rendered when the user lacks all listed permissions. Defaults to nothing. */
  fallback?: ReactNode;
}

/** Renders `children` only if the user has at least one of the listed permissions. */
export function PermissionGuard({ permissions, children, fallback = null }: PermissionGuardProps) {
  const allowed = useHasAnyPermission(...permissions);
  return <>{allowed ? children : fallback}</>;
}
