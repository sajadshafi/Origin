import { http } from "@/shared/api";
import type { AuthUser } from "./types";

/**
 * Session-lifecycle endpoints owned by the auth infrastructure (not the login UI
 * feature). `getCurrentUser` restores the session on a page refresh; the login /
 * register / forgot-password entry flows live in `features/auth`.
 */
export const sessionApi = {
  getCurrentUser: () => http.get<AuthUser>("/auth/me"),
  logout: () => http.post<void>("/auth/logout"),
};

export const authQueryKeys = {
  currentUser: ["auth", "me"] as const,
};
