import { http } from "@/shared/api";
import type { LoginRequest, LoginResponse, ForgotPasswordRequest } from "../types/auth.types";

/**
 * Auth entry-flow endpoints. Session lifecycle (`/auth/me`, `/auth/logout`,
 * `/auth/refresh`) lives in `shared/auth` — this module owns only the flows that
 * start a session from the login UI.
 */
export const authApi = {
  login: (payload: LoginRequest) => http.post<LoginResponse>("/auth/login", payload),

  forgotPassword: (payload: ForgotPasswordRequest) =>
    http.post<{ sent: boolean }>("/auth/forgot-password", payload),
};
