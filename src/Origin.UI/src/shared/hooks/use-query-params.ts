import { useCallback } from "react";
import { useSearchParams } from "react-router-dom";

/**
 * Thin wrapper over react-router's `useSearchParams` with typed getters and a
 * merge-based setter. `useTableQueryState` builds on this; use it directly for
 * one-off query-string state.
 */
export function useQueryParams() {
  const [params, setParams] = useSearchParams();

  const get = useCallback((key: string) => params.get(key), [params]);

  const getNumber = useCallback(
    (key: string, fallback?: number) => {
      const raw = params.get(key);
      if (raw === null) return fallback;
      const n = Number(raw);
      return Number.isFinite(n) ? n : fallback;
    },
    [params],
  );

  /** Merge a partial query into the URL. `undefined`/`null` values remove the key. */
  const set = useCallback(
    (
      next: Record<string, string | number | null | undefined>,
      options: { replace?: boolean } = { replace: true },
    ) => {
      setParams(
        (prev) => {
          const merged = new URLSearchParams(prev);
          for (const [key, value] of Object.entries(next)) {
            if (value === null || value === undefined || value === "") merged.delete(key);
            else merged.set(key, String(value));
          }
          return merged;
        },
        { replace: options.replace },
      );
    },
    [setParams],
  );

  return { params, get, getNumber, set };
}
