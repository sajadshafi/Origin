import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { todosApi } from "../api/todos.api";
import type { TodoListParams } from "../types/todos.types";
import { todoKeys } from "./todo-keys";

/**
 * Paged todo list. `keepPreviousData` keeps the current page visible while the
 * next page/filter loads, so the table doesn't flash empty on every change.
 */
export function useTodos(params: TodoListParams) {
  return useQuery({
    queryKey: todoKeys.list(params),
    queryFn: () => todosApi.list(params),
    placeholderData: keepPreviousData,
  });
}
