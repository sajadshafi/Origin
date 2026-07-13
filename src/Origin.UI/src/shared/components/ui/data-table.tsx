import { type ReactNode } from "react";
import { ArrowDown, ArrowUp, ChevronsUpDown } from "lucide-react";
import { cn } from "@/shared/lib/utils";
import type { SortDirection } from "@/shared/api";
import { Skeleton } from "./skeleton";
import { EmptyState } from "./empty-state";

export interface ColumnDef<T> {
  /** Unique column id — also the backend sort field when `sortable` is set. */
  id: string;
  header: ReactNode;
  cell: (row: T) => ReactNode;
  sortable?: boolean;
  className?: string;
  headerClassName?: string;
}

interface DataTableProps<T> {
  columns: ColumnDef<T>[];
  data: T[] | undefined;
  rowKey: (row: T) => string | number;
  isLoading?: boolean;
  onRowClick?: (row: T) => void;
  /** Active sort column + direction (controlled). */
  sort?: { field: string; direction: SortDirection };
  /** Header click handler — cycles asc → desc → off in the parent. */
  onSortToggle?: (field: string) => void;
  emptyMessage?: string;
  skeletonRows?: number;
}

/**
 * Controlled, generic listing table. The parent owns sorting and pagination
 * (typically via `useTableQueryState`); this component only renders and reports
 * header clicks. Feature tables are thin wrappers that supply `columns`.
 */
export function DataTable<T>({
  columns,
  data,
  rowKey,
  isLoading,
  onRowClick,
  sort,
  onSortToggle,
  emptyMessage = "No records found.",
  skeletonRows = 8,
}: DataTableProps<T>) {
  const showEmpty = !isLoading && (!data || data.length === 0);

  return (
    <div className="w-full overflow-x-auto">
      <table className="w-full min-w-[640px] border-collapse text-sm">
        <thead>
          <tr className="border-b border-border text-left text-xs uppercase tracking-wide text-muted-foreground">
            {columns.map((col) => {
              const isSorted = sort?.field === col.id;
              return (
                <th
                  key={col.id}
                  className={cn("px-4 py-3 font-medium", col.headerClassName)}
                >
                  {col.sortable && onSortToggle ? (
                    <button
                      type="button"
                      onClick={() => onSortToggle(col.id)}
                      className="inline-flex items-center gap-1.5 hover:text-foreground"
                    >
                      {col.header}
                      {!isSorted && <ChevronsUpDown className="size-3.5 opacity-50" />}
                      {isSorted && sort?.direction === "asc" && <ArrowUp className="size-3.5" />}
                      {isSorted && sort?.direction === "desc" && <ArrowDown className="size-3.5" />}
                    </button>
                  ) : (
                    col.header
                  )}
                </th>
              );
            })}
          </tr>
        </thead>
        <tbody>
          {isLoading &&
            Array.from({ length: skeletonRows }).map((_, i) => (
              <tr key={i} className="border-b border-border">
                {columns.map((col) => (
                  <td key={col.id} className="px-4 py-3.5">
                    <Skeleton className="h-4 w-24" />
                  </td>
                ))}
              </tr>
            ))}

          {!isLoading &&
            data?.map((row) => (
              <tr
                key={rowKey(row)}
                onClick={onRowClick ? () => onRowClick(row) : undefined}
                className={cn(
                  "border-b border-border transition-colors last:border-0",
                  onRowClick && "cursor-pointer hover:bg-muted/50",
                )}
              >
                {columns.map((col) => (
                  <td key={col.id} className={cn("px-4 py-3.5", col.className)}>
                    {col.cell(row)}
                  </td>
                ))}
              </tr>
            ))}
        </tbody>
      </table>

      {showEmpty && <EmptyState className="py-16" title={emptyMessage} />}
    </div>
  );
}
