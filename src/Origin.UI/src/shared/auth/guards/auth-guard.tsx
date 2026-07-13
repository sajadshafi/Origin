import type { ReactNode } from "react";
import { Navigate, useLocation } from "react-router-dom";
import { AUTH_PATHS } from "@/shared/lib/routes";
import { useAuth } from "../hooks/use-auth";
import { AuthSplash } from "../components/auth-splash";

/**
 * Client-side gate for the protected route tree. While the session is being
 * restored it shows a splash; an unauthenticated user is redirected to login with
 * the attempted path preserved in `?redirect=` so they land back after signing in.
 */
export function AuthGuard({ children }: { children: ReactNode }) {
  const { isAuthenticated, isLoading } = useAuth();
  const location = useLocation();

  if (isLoading) return <AuthSplash />;

  if (!isAuthenticated) {
    const redirect = encodeURIComponent(location.pathname + location.search);
    return <Navigate to={`${AUTH_PATHS.LOGIN}?redirect=${redirect}`} replace />;
  }

  return <>{children}</>;
}
