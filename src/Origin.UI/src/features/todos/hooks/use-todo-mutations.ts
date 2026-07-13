import { useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { todosApi } from "../api/todos.api";
import type { TodoCreatePayload, TodoUpdatePayload } from "../types/todos.types";
import { todoKeys } from "./todo-keys";

/** Create a todo, then refresh every todo list. */
export function useCreateTodo() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: TodoCreatePayload) => todosApi.create(payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: todoKeys.lists() });
      toast.success("Todo created");
    },
  });
}

/** Update a todo (title + completion together), then refresh every list. */
export function useUpdateTodo(id: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: TodoUpdatePayload) => todosApi.update(id, payload),
    onSuccess: (updated) => {
      queryClient.setQueryData(todoKeys.detail(id), updated);
      queryClient.invalidateQueries({ queryKey: todoKeys.lists() });
      toast.success("Todo updated");
    },
  });
}

/** Delete a todo, then refresh every list. */
export function useDeleteTodo() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => todosApi.remove(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: todoKeys.lists() });
      toast.success("Todo deleted");
    },
    onError: () => toast.error("Could not delete todo"),
  });
}
