import { db } from "../db";

/** Returns the authenticated userId for a request, or null if the bearer is invalid. */
export function authUserId(request: Request): string | null {
  const bearer = request.headers.get("Authorization")?.replace("Bearer ", "") ?? "";
  return db.accessTokens.get(bearer) ?? null;
}
