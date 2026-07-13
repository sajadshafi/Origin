import { useMutation } from "@tanstack/react-query";
import { sessionApi } from "../session-api";
import { useAuth } from "./use-auth";

/**
 * Logs the user out: tells the backend to revoke the session, then clears local
 * tokens + user state (which trips the AuthGuard into redirecting to login).
 * Local state is cleared even if the network call fails, so the user is never
 * stuck "logged in" client-side.
 */
export function useLogout() {
  const { clearSession } = useAuth();

  return useMutation({
    mutationFn: sessionApi.logout,
    onSettled: () => clearSession(),
  });
}
