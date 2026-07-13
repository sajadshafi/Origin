import type { AxiosRequestConfig } from "axios";
import { apiClient } from "./client";
import { toApiError } from "./errors";

/**
 * Typed HTTP helpers that every feature API module builds on. Each one:
 *  - returns the response body directly as `T` - the backend has no success envelope,
 *    a 200/201 body IS the value (see `types.ts`'s doc comment),
 *  - normalizes any thrown value into an `ApiError` (so callers catch one type).
 *
 * Feature code should never touch `apiClient` directly — go through these so the
 * error contract stays consistent everywhere.
 */
async function request<T>(config: AxiosRequestConfig): Promise<T> {
  try {
    const response = await apiClient.request<T>(config);
    return response.data;
  } catch (error) {
    throw toApiError(error);
  }
}

export const http = {
  get: <T>(url: string, config?: AxiosRequestConfig): Promise<T> =>
    request<T>({ ...config, url, method: "GET" }),

  post: <T>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<T> =>
    request<T>({ ...config, url, method: "POST", data }),

  put: <T>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<T> =>
    request<T>({ ...config, url, method: "PUT", data }),

  patch: <T>(url: string, data?: unknown, config?: AxiosRequestConfig): Promise<T> =>
    request<T>({ ...config, url, method: "PATCH", data }),

  del: <T>(url: string, config?: AxiosRequestConfig): Promise<T> =>
    request<T>({ ...config, url, method: "DELETE" }),
};
