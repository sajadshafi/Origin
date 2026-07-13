import { useCallback, useEffect, useRef, useState, type ReactNode } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { configureApiClient } from "@/shared/api";
import { AuthContext } from "./auth-context";
import { sessionApi, authQueryKeys } from "./session-api";
import {
  clearTokens,
  getAccessToken,
  getRefreshToken,
  hasSession,
  setTokens,
} from "./token-storage";
import type { AuthUser } from "./types";

/**
 * Owns all authenticated-user state and wires the API client to the token store.
 *
 * On mount it configures `apiClient` with the token getters and the refresh/401
 * callbacks, then restores the session by calling `GET /auth/me` whenever tokens
 * exist. Feature login/logout hooks push into this provider via `useAuth().setUser`.
 */
export function AuthProvider({ children }: { children: ReactNode }) {
  const queryClient = useQueryClient();
  const [user, setUser] = useState<AuthUser | null>(null);

  const clearSession = useCallback(() => {
    clearTokens();
    setUser(null);
    queryClient.clear();
  }, [queryClient]);

  // A ref lets the (module-level, non-React) API client call the latest handler
  // without re-configuring the interceptor on every render.
  const onUnauthorizedRef = useRef(clearSession);
  onUnauthorizedRef.current = clearSession;

  // Configure the client exactly once, before the first request goes out.
  useState(() => {
    configureApiClient({
      getAccessToken,
      getRefreshToken,
      onTokensRefreshed: setTokens,
      onUnauthorized: () => onUnauthorizedRef.current(),
    });
  });

  // Restore the session from the token cookie on a fresh page load.
  const shouldRestore = user === null && hasSession();
  const { data, isFetching, isError } = useQuery({
    queryKey: authQueryKeys.currentUser,
    queryFn: sessionApi.getCurrentUser,
    enabled: shouldRestore,
    retry: false,
    staleTime: Infinity,
  });

  useEffect(() => {
    if (data) setUser(data);
  }, [data]);

  // A failed restore (expired/invalid tokens) means "not logged in" — clear them.
  useEffect(() => {
    if (isError) clearTokens();
  }, [isError]);

  const isLoading = shouldRestore && isFetching;

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: user !== null,
        isLoading,
        setUser,
        clearSession,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
