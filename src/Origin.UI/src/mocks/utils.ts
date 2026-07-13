import { HttpResponse, type JsonBodyType } from "msw";
import { env } from "@/shared/config";

/** Build a full mock URL from a path, e.g. url("/todos") using VITE_API_URL. */
export const url = (path: string): string => `${env.apiUrl}${path}`;

/**
 * Success response matching the real backend: the body IS the value, no envelope
 * (see `shared/api/types.ts`'s doc comment). `message` is accepted for readability at
 * call sites but intentionally unused - keeping it as a no-op parameter (rather than
 * removing it) avoids a noisy diff across every handler that still passes one.
 */
export function ok<T extends JsonBodyType>(data: T, _message = "OK", status = 200) {
  if (status === 204) return new HttpResponse(null, { status });
  return HttpResponse.json(data, { status });
}

/** RFC-7807-ish error body the app's `toApiError` understands. */
export function fail(status: number, detail: string, errors?: Record<string, string[]>) {
  return HttpResponse.json({ title: "Error", status, detail, errors }, { status });
}

export function randomId(prefix = ""): string {
  return prefix + Math.random().toString(36).slice(2, 10);
}

export function token(): string {
  return randomId("tok_") + randomId();
}

interface PageArgs<T> {
  items: T[];
  page: number;
  pageSize: number;
}

/** Slice an already-filtered/sorted array into the app's PagedResult shape. */
export function paginate<T>({ items, page, pageSize }: PageArgs<T>) {
  const totalCount = items.length;
  const start = (page - 1) * pageSize;
  return {
    items: items.slice(start, start + pageSize),
    page,
    pageSize,
    totalCount,
    totalPages: Math.max(1, Math.ceil(totalCount / pageSize)),
  };
}

/** Read pagination/search/sort/filter params off a request URL. */
export function readListParams(request: Request) {
  const u = new URL(request.url);
  const get = (k: string) => u.searchParams.get(k) ?? undefined;
  return {
    page: Number(get("page") ?? 1),
    pageSize: Number(get("pageSize") ?? 10),
    searchText: get("searchText")?.toLowerCase(),
    sortBy: get("sortBy"),
    sortDirection: (get("sortDirection") as "asc" | "desc") ?? "asc",
    getFilter: get,
  };
}

/** Generic multi-field sort comparator honoring direction. */
export function sortBy<T>(items: T[], field: string | undefined, dir: "asc" | "desc"): T[] {
  if (!field) return items;
  const sorted = [...items].sort((a, b) => {
    const av = (a as Record<string, unknown>)[field];
    const bv = (b as Record<string, unknown>)[field];
    if (typeof av === "number" && typeof bv === "number") return av - bv;
    return String(av).localeCompare(String(bv));
  });
  return dir === "desc" ? sorted.reverse() : sorted;
}

/** Simulated network latency so loading states are visible in the demo. */
export const LATENCY_MS = 350;
