import type { ListQueryParams } from "@/shared/api";

/**
 * Mirrors the backend's Todo response DTOs exactly — `CreateTodoResponse`,
 * `UpdateTodoResponse`, `GetTodoByIdResponse`, and `GetTodosResponse` are all
 * structurally `(Guid Id, string Title, bool IsCompleted)`. There is nothing else
 * (no timestamps, no owner) — Todo is deliberately the smallest possible aggregate.
 */
export interface Todo {
  id: string;
  title: string;
  isCompleted: boolean;
}

/** Payload accepted by `POST /api/v1/todos` — create only ever takes a title. */
export interface TodoCreatePayload {
  title: string;
}

/**
 * Payload accepted by `PUT /api/v1/todos/{id}` — the backend's `UpdateTodoBody`
 * requires both fields together, so a title-only "rename" isn't possible; callers
 * that only mean to toggle completion must resend the current title too.
 */
export interface TodoUpdatePayload {
  title: string;
  isCompleted: boolean;
}

/** Query params for the todo listing endpoint. */
export interface TodoListParams extends ListQueryParams {
  /** Client-side convenience filter (mock backend only — the real API pages only). */
  status?: "completed" | "pending" | "";
}
