import type { AuthTokens } from "@/shared/api/types";

/**
 * Token persistence for the SPA. Tokens live in cookies (readable by JS in this
 * pure-SPA setup) so a page refresh restores the session. If you move to a
 * Backend-for-Frontend, swap this module to keep the access token in an HttpOnly
 * cookie set by the BFF — nothing else in the app needs to change.
 */
const ACCESS_KEY = "__at";
const REFRESH_KEY = "__rt";
const EXPIRY_KEY = "__exp";

function readCookie(name: string): string | null {
  if (typeof document === "undefined") return null;
  return (
    document.cookie
      .split("; ")
      .find((row) => row.startsWith(`${name}=`))
      ?.slice(name.length + 1) ?? null
  );
}

function writeCookie(name: string, value: string, expires: Date): void {
  const secure = window.location.protocol === "https:" ? "; Secure" : "";
  document.cookie = `${name}=${encodeURIComponent(value)}; SameSite=Strict${secure}; expires=${expires.toUTCString()}; path=/`;
}

function removeCookie(name: string): void {
  document.cookie = `${name}=; SameSite=Strict; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/`;
}

export function getAccessToken(): string | null {
  const raw = readCookie(ACCESS_KEY);
  return raw ? decodeURIComponent(raw) : null;
}

export function getRefreshToken(): string | null {
  const raw = readCookie(REFRESH_KEY);
  return raw ? decodeURIComponent(raw) : null;
}

export function setTokens({
  accessToken,
  refreshToken,
  accessTokenExpiration,
  refreshTokenExpiration,
}: AuthTokens): void {
  const refreshExpiry = new Date(refreshTokenExpiration);
  writeCookie(ACCESS_KEY, accessToken, new Date(accessTokenExpiration));
  writeCookie(REFRESH_KEY, refreshToken, refreshExpiry);
  writeCookie(EXPIRY_KEY, accessTokenExpiration, refreshExpiry);
}

export function clearTokens(): void {
  removeCookie(ACCESS_KEY);
  removeCookie(REFRESH_KEY);
  removeCookie(EXPIRY_KEY);
}

export function hasSession(): boolean {
  return getAccessToken() !== null || getRefreshToken() !== null;
}
