import { useState } from "react";
import { Pencil, Plus, Trash2 } from "lucide-react";
import {
  Button,
  ContentCard,
  DataTable,
  Pagination,
  PageHeader,
  SearchInput,
  Select,
  type ColumnDef,
} from "@/shared/components/ui";
import { useTableQueryState } from "@/shared/hooks";
import { TodoStatusBadge } from "../components/todo-status-badge";
import { TodoFormModal } from "../components/todo-form-modal";
import { DeleteTodoDialog } from "../components/delete-todo-dialog";
import { useTodos, useUpdateTodo } from "../hooks";
import type { Todo } from "../types/todos.types";

const STATUS_FILTER = [
  { label: "All statuses", value: "" },
  { label: "Completed", value: "completed" },
  { label: "Pending", value: "pending" },
];

function ToggleCompleteCell({ todo }: { todo: Todo }) {
  const update = useUpdateTodo(todo.id);
  return (
    <input
      type="checkbox"
      aria-label={todo.isCompleted ? "Mark as pending" : "Mark as completed"}
      className="size-4 rounded border-input accent-primary"
      checked={todo.isCompleted}
      disabled={update.isPending}
      onChange={(e) => update.mutate({ title: todo.title, isCompleted: e.target.checked })}
      onClick={(e) => e.stopPropagation()}
    />
  );
}

export function TodoListPage() {
  const table = useTableQueryState({
    defaultSort: { field: "title", direction: "asc" },
    filterKeys: ["status"],
  });

  const { data, isLoading, isFetching } = useTodos({
    ...table.apiParams,
    status: (table.getFilter("status") || undefined) as "completed" | "pending" | undefined,
  });

  const [formOpen, setFormOpen] = useState(false);
  const [editing, setEditing] = useState<Todo | undefined>();
  const [deleting, setDeleting] = useState<Todo | undefined>();

  const openCreate = () => {
    setEditing(undefined);
    setFormOpen(true);
  };
  const openEdit = (todo: Todo) => {
    setEditing(todo);
    setFormOpen(true);
  };

  const columns: ColumnDef<Todo>[] = [
    {
      id: "done",
      header: "",
      headerClassName: "w-0",
      cell: (t) => <ToggleCompleteCell todo={t} />,
    },
    {
      id: "title",
      header: "Title",
      sortable: true,
      cell: (t) => (
        <span className={t.isCompleted ? "text-muted-foreground line-through" : "font-medium"}>
          {t.title}
        </span>
      ),
    },
    { id: "status", header: "Status", cell: (t) => <TodoStatusBadge isCompleted={t.isCompleted} /> },
    {
      id: "actions",
      header: "",
      headerClassName: "w-0",
      cell: (t) => (
        <div className="flex justify-end gap-1" onClick={(e) => e.stopPropagation()}>
          <Button variant="ghost" size="icon" className="size-8" onClick={() => openEdit(t)}>
            <Pencil className="size-4" />
          </Button>
          <Button
            variant="ghost"
            size="icon"
            className="size-8 text-destructive hover:text-destructive"
            onClick={() => setDeleting(t)}
          >
            <Trash2 className="size-4" />
          </Button>
        </div>
      ),
    },
  ];

  return (
    <div className="space-y-6">
      <PageHeader
        title="Todos"
        description="Track what needs to get done."
        actions={
          <Button onClick={openCreate}>
            <Plus />
            New todo
          </Button>
        }
      />

      <ContentCard flush>
        <div className="flex flex-col gap-3 border-b border-border p-4 lg:flex-row lg:items-center">
          <SearchInput
            value={table.search}
            onChange={table.setSearch}
            placeholder="Search todos…"
            className="lg:max-w-xs"
          />
          <div className="flex flex-1 flex-wrap items-center gap-2 lg:justify-end">
            <Select
              className="w-full sm:w-44"
              value={table.getFilter("status")}
              onChange={(e) => table.setFilter("status", e.target.value)}
              options={STATUS_FILTER}
            />
            {table.activeFilterCount > 0 && (
              <Button variant="ghost" onClick={table.clearAll}>
                Clear
              </Button>
            )}
          </div>
        </div>

        <DataTable
          columns={columns}
          data={data?.items}
          rowKey={(t) => t.id}
          isLoading={isLoading}
          sort={table.sort}
          onSortToggle={table.toggleSort}
          emptyMessage="No todos match your filters."
        />

        {data && data.totalCount > 0 && (
          <div className="border-t border-border">
            <Pagination
              page={table.page}
              pageSize={table.pageSize}
              totalCount={data.totalCount}
              onPageChange={table.setPage}
              onPageSizeChange={table.setPageSize}
            />
          </div>
        )}
      </ContentCard>

      <TodoFormModal open={formOpen} onClose={() => setFormOpen(false)} todo={editing} />
      <DeleteTodoDialog todo={deleting} onClose={() => setDeleting(undefined)} />

      {isFetching && !isLoading && (
        <span className="sr-only" role="status">
          Updating results
        </span>
      )}
    </div>
  );
}
