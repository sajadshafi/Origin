import { useMutation, useQueryClient } from "@tanstack/react-query";
import { authQueryKeys, sessionApi, setTokens, useAuth } from "@/shared/auth";
import { authApi } from "../api/auth.api";
import type { LoginResponse } from "../types/auth.types";

/**
 * Login mutation. `POST /auth/login` returns only a token set (no user - see
 * `LoginResponse`), so on success this persists the tokens, then makes one follow-up
 * `GET /auth/me` call to populate the auth context and seed its cache - the app is
 * fully authenticated once this mutation settles, no separate restore step needed.
 */
export function useLogin() {
  const { setUser } = useAuth();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: authApi.login,
    onSuccess: async (tokens: LoginResponse) => {
      setTokens(tokens);
      const user = await sessionApi.getCurrentUser();
      setUser(user);
      queryClient.setQueryData(authQueryKeys.currentUser, user);
    },
  });
}
