import { http, delay } from "msw";
import type { AuthTokens } from "@/shared/api";
import { db } from "../db";
import { fail, LATENCY_MS, ok, token, url } from "../utils";

/** Mint a fresh token pair for a user and register them as valid. */
function issueTokens(userId: string): AuthTokens {
  const accessToken = token();
  const refreshToken = token();
  db.accessTokens.set(accessToken, userId);
  db.refreshTokens.set(refreshToken, userId);
  return {
    accessToken,
    refreshToken,
    accessTokenExpiration: new Date(Date.now() + 15 * 60_000).toISOString(),
    refreshTokenExpiration: new Date(Date.now() + 7 * 24 * 60 * 60_000).toISOString(),
  };
}

export const authHandlers = [
  // Login returns only the token set - no user, matching the real backend's
  // LoginResponse. The client fetches /auth/me separately (see useLogin).
  http.post(url("/auth/login"), async ({ request }) => {
    await delay(LATENCY_MS);
    const { email, password } = (await request.json()) as { email: string; password: string };
    const user = db.users.find((u) => u.email === email);

    if (!user || user.password !== password) {
      return fail(401, "Invalid email or password.");
    }

    return ok(issueTokens(user.id));
  }),

  http.post(url("/auth/refresh"), async ({ request }) => {
    const { refreshToken } = (await request.json()) as { refreshToken: string };
    const userId = db.refreshTokens.get(refreshToken);
    if (!userId) return fail(401, "Invalid refresh token.");

    // Rotate: invalidate the used refresh token, issue a new pair.
    db.refreshTokens.delete(refreshToken);
    return ok(issueTokens(userId));
  }),

  http.get(url("/auth/me"), async ({ request }) => {
    await delay(LATENCY_MS);
    const auth = request.headers.get("Authorization")?.replace("Bearer ", "") ?? "";
    const userId = db.accessTokens.get(auth);
    const user = userId && db.users.find((u) => u.id === userId);
    if (!user) return fail(401, "Unauthorized.");
    return ok(db.publicUser(user));
  }),

  // 204 No Content, matching the real LogoutEndpoint.
  http.post(url("/auth/logout"), async ({ request }) => {
    const auth = request.headers.get("Authorization")?.replace("Bearer ", "") ?? "";
    db.accessTokens.delete(auth);
    return ok(null, "Signed out", 204);
  }),

  // Mock-only: the real backend doesn't implement forgot-password yet (see
  // CLAUDE.md's "Known deviations from the reference spec") - this keeps the UI
  // flow demoable without claiming a real endpoint exists.
  http.post(url("/auth/forgot-password"), async () => {
    await delay(LATENCY_MS);
    return ok({ sent: true }, "Reset link sent");
  }),
];
