import { http, type PagedResult } from "@/shared/api";
import type { Todo, TodoCreatePayload, TodoUpdatePayload, TodoListParams } from "../types/todos.types";

const BASE = "/todos";

/**
 * All todo HTTP calls. Pure functions returning domain types — the react-query
 * hooks in `../hooks` wrap these with caching and invalidation. Components never
 * import this module directly; they use the hooks.
 */
export const todosApi = {
  list: (params: TodoListParams) => http.get<PagedResult<Todo>>(BASE, { params }),

  getById: (id: string) => http.get<Todo>(`${BASE}/${id}`),

  create: (payload: TodoCreatePayload) => http.post<Todo>(BASE, payload),

  update: (id: string, payload: TodoUpdatePayload) => http.put<Todo>(`${BASE}/${id}`, payload),

  remove: (id: string) => http.del<void>(`${BASE}/${id}`),
};
