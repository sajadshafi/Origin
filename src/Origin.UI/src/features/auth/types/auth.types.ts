import type { AuthTokens } from "@/shared/api";

export interface LoginRequest {
  email: string;
  password: string;
}

/**
 * What `POST /auth/login` returns: the token set only (`LoginResponse` on the backend) -
 * no user. Fetch the user separately via `GET /auth/me` after storing the tokens (see
 * `useLogin`).
 */
export type LoginResponse = AuthTokens;

export interface ForgotPasswordRequest {
  email: string;
}
