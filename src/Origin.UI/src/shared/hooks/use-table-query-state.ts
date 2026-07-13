import { useCallback, useMemo } from "react";
import type { SortDirection, ListQueryParams } from "@/shared/api";
import { useQueryParams } from "./use-query-params";

export interface TableSort {
  field: string;
  direction: SortDirection;
}

interface TableQueryConfig {
  defaultPageSize?: number;
  defaultSort?: TableSort;
  /** Filter param names this table owns — each becomes its own URL param. */
  filterKeys?: string[];
}

/**
 * Single source of truth for a listing page's pagination, search, sort and filters
 * — all stored in the URL query string rather than `useState`. Gives shareable,
 * bookmarkable, back-button-friendly views and a ready `apiParams` object that maps
 * straight onto the backend `ListQueryParams`.
 *
 * All setters reset `page` to 1 (except `setPage`) and replace history (no spam).
 */
export function useTableQueryState(config: TableQueryConfig = {}) {
  const { get, getNumber, set } = useQueryParams();
  const defaultPageSize = config.defaultPageSize ?? 10;
  const filterKeys = useMemo(() => config.filterKeys ?? [], [config.filterKeys]);

  const page = getNumber("page", 1) ?? 1;
  const pageSize = getNumber("pageSize", defaultPageSize) ?? defaultPageSize;
  const search = get("search") ?? "";

  const sortField = get("sortBy") ?? config.defaultSort?.field;
  const sortDir = (get("sortDir") as SortDirection | null) ?? config.defaultSort?.direction;
  const sort = useMemo<TableSort | undefined>(
    () => (sortField ? { field: sortField, direction: sortDir ?? "asc" } : undefined),
    [sortField, sortDir],
  );

  const update = useCallback(
    (query: Record<string, string | number | null | undefined>, resetPage = true) => {
      set(resetPage ? { ...query, page: undefined } : query);
    },
    [set],
  );

  const setPage = useCallback(
    (next: number) => update({ page: next <= 1 ? undefined : next }, false),
    [update],
  );

  const setPageSize = useCallback(
    (next: number) => update({ pageSize: next === defaultPageSize ? undefined : next }),
    [update, defaultPageSize],
  );

  const setSearch = useCallback(
    (next: string) => update({ search: next || undefined }),
    [update],
  );

  /** Cycle a column: unsorted → asc → desc → cleared. */
  const toggleSort = useCallback(
    (field: string) => {
      if (sort?.field !== field) update({ sortBy: field, sortDir: "asc" });
      else if (sort.direction === "asc") update({ sortBy: field, sortDir: "desc" });
      else update({ sortBy: undefined, sortDir: undefined });
    },
    [sort, update],
  );

  const getFilter = useCallback((key: string) => get(key) ?? "", [get]);

  const setFilter = useCallback(
    (key: string, value: string | null | undefined) => update({ [key]: value || undefined }),
    [update],
  );

  const clearAll = useCallback(() => {
    update({
      search: undefined,
      sortBy: undefined,
      sortDir: undefined,
      ...Object.fromEntries(filterKeys.map((k) => [k, undefined])),
    });
  }, [update, filterKeys]);

  const filters = useMemo(
    () => Object.fromEntries(filterKeys.map((k) => [k, get(k) ?? undefined])),
    [filterKeys, get],
  );

  const activeFilterCount = filterKeys.filter((k) => get(k)).length + (search ? 1 : 0);

  /**
   * The strongly-typed base params (pagination/search/sort). Feature list pages
   * spread this and add their own typed filters, e.g.
   * `useTodos({ ...apiParams, status: getFilter("status") || undefined })`.
   */
  const apiParams: ListQueryParams = useMemo(
    () => ({
      page,
      pageSize,
      searchText: search || undefined,
      sortBy: sort?.field,
      sortDirection: sort?.direction,
    }),
    [page, pageSize, search, sort],
  );

  return {
    page,
    pageSize,
    search,
    sort,
    filters,
    activeFilterCount,
    setPage,
    setPageSize,
    setSearch,
    toggleSort,
    getFilter,
    setFilter,
    clearAll,
    apiParams,
  };
}
