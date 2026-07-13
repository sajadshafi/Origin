import { ConfirmDialog } from "@/shared/components/ui";
import type { Todo } from "../types/todos.types";
import { useDeleteTodo } from "../hooks";

interface DeleteTodoDialogProps {
  /** The todo to delete, or undefined when the dialog is closed. */
  todo: Todo | undefined;
  onClose: () => void;
}

export function DeleteTodoDialog({ todo, onClose }: DeleteTodoDialogProps) {
  const { mutate, isPending } = useDeleteTodo();

  const handleConfirm = () => {
    if (!todo) return;
    mutate(todo.id, { onSuccess: onClose });
  };

  return (
    <ConfirmDialog
      open={!!todo}
      onClose={onClose}
      onConfirm={handleConfirm}
      title={`Delete "${todo?.title}"?`}
      description="This permanently removes the todo."
      confirmLabel="Delete"
      destructive
      isLoading={isPending}
    />
  );
}
