import axios, {
  AxiosError,
  type AxiosInstance,
  type InternalAxiosRequestConfig,
} from "axios";
import { env } from "@/shared/config/env";
import type { AuthTokens } from "./types";

/**
 * The single Axios instance every feature API module uses. It owns:
 *  - attaching the bearer token to each request,
 *  - a one-shot 401 → refresh → retry flow with a queue so concurrent 401s only
 *    trigger a single refresh call,
 *  - notifying the auth layer when a refresh succeeds or definitively fails.
 *
 * The client stays decoupled from where tokens are stored: the auth provider wires
 * the getters/callbacks via `configureApiClient()` on mount. Nothing here imports
 * React or the auth context.
 */

/** Endpoints that must never receive an Authorization header or trigger a refresh. */
const AUTH_ENDPOINTS = ["/auth/login", "/auth/refresh", "/auth/register", "/auth/forgot-password"];

interface ClientHooks {
  getAccessToken: () => string | null;
  getRefreshToken: () => string | null;
  /** Called with the new token set after a successful refresh. */
  onTokensRefreshed: (tokens: AuthTokens) => void;
  /** Called when a 401 could not be recovered (no refresh token, or refresh failed). */
  onUnauthorized: () => void;
}

// No-op defaults so the client is usable before the provider configures it.
const hooks: ClientHooks = {
  getAccessToken: () => null,
  getRefreshToken: () => null,
  onTokensRefreshed: () => {},
  onUnauthorized: () => {},
};

export function configureApiClient(overrides: Partial<ClientHooks>): void {
  Object.assign(hooks, overrides);
}

const isAuthEndpoint = (url?: string): boolean =>
  !!url && AUTH_ENDPOINTS.some((endpoint) => url.includes(endpoint));

// ── Refresh coordination ────────────────────────────────────────────────────
interface QueueItem {
  resolve: (token: string) => void;
  reject: (error: unknown) => void;
}

let isRefreshing = false;
let pendingQueue: QueueItem[] = [];

const drainQueue = (error: unknown, token: string | null): void => {
  pendingQueue.forEach(({ resolve, reject }) => (token ? resolve(token) : reject(error)));
  pendingQueue = [];
};

// Interceptor-free instance for the refresh call itself — avoids recursive refresh loops.
const refreshInstance = axios.create({ baseURL: env.apiUrl });

const performRefresh = async (
  original: InternalAxiosRequestConfig & { _retry?: boolean },
): Promise<unknown> => {
  // A refresh is already in flight — park this request until it resolves.
  if (isRefreshing) {
    return new Promise<string>((resolve, reject) => {
      pendingQueue.push({ resolve, reject });
    }).then((token) => {
      original.headers.set("Authorization", `Bearer ${token}`);
      return apiClient(original);
    });
  }

  original._retry = true;
  isRefreshing = true;

  try {
    const refreshToken = hooks.getRefreshToken();
    if (!refreshToken) throw new Error("No refresh token available");

    const { data: tokens } = await refreshInstance.post<AuthTokens>("/auth/refresh", {
      refreshToken,
    });

    hooks.onTokensRefreshed(tokens);
    drainQueue(null, tokens.accessToken);
    original.headers.set("Authorization", `Bearer ${tokens.accessToken}`);
    return apiClient(original);
  } catch (error) {
    drainQueue(error, null);
    hooks.onUnauthorized();
    throw error;
  } finally {
    isRefreshing = false;
  }
};

// ── Instance ─────────────────────────────────────────────────────────────────
const createClient = (): AxiosInstance => {
  const instance = axios.create({
    baseURL: env.apiUrl,
    timeout: 30_000,
    headers: { "Content-Type": "application/json" },
  });

  instance.interceptors.request.use((config) => {
    const token = hooks.getAccessToken();
    if (token && !isAuthEndpoint(config.url)) {
      config.headers.set("Authorization", `Bearer ${token}`);
    }
    return config;
  });

  instance.interceptors.response.use(
    (response) => response,
    (error: unknown) => {
      const axiosError = error as AxiosError;
      const original = axiosError.config as
        | (InternalAxiosRequestConfig & { _retry?: boolean })
        | undefined;
      const status = axiosError.response?.status;

      // Only attempt refresh for a genuine 401 on a non-auth endpoint we haven't
      // already retried, and only when a refresh token actually exists — otherwise
      // an unauthenticated 401 (e.g. /auth/me on the login page) would fire a doomed
      // refresh and bounce the user in a redirect loop.
      const canRefresh =
        status === 401 &&
        original !== undefined &&
        !original._retry &&
        !isAuthEndpoint(original.url) &&
        !!hooks.getRefreshToken();

      if (canRefresh) return performRefresh(original!);
      if (status === 401 && !isAuthEndpoint(original?.url)) hooks.onUnauthorized();

      return Promise.reject(error); // normalized into ApiError at the http.ts boundary
    },
  );

  return instance;
};

export const apiClient: AxiosInstance = createClient();
