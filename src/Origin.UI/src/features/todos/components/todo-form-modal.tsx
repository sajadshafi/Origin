import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Button, FormField, Input, Modal } from "@/shared/components/ui";
import { ApiError } from "@/shared/api";
import { todoSchema, type TodoSchema } from "../validation/todos.schema";
import type { Todo } from "../types/todos.types";
import { useCreateTodo, useUpdateTodo } from "../hooks";

interface TodoFormModalProps {
  open: boolean;
  onClose: () => void;
  /** Pass a todo to edit; omit to create. */
  todo?: Todo;
}

const EMPTY: TodoSchema = { title: "", isCompleted: false };

/**
 * Create/edit todo modal. A single form serves both modes — the presence of
 * `todo` decides which mutation runs and whether the "completed" toggle renders.
 * Create only ever sends a title (the backend's `CreateTodoRequest` has no other
 * field); edit sends title + isCompleted together, since the backend's update
 * body requires both.
 */
export function TodoFormModal({ open, onClose, todo }: TodoFormModalProps) {
  const isEdit = !!todo;

  const {
    register,
    handleSubmit,
    reset,
    setError,
    formState: { errors },
  } = useForm<TodoSchema>({ resolver: zodResolver(todoSchema), defaultValues: EMPTY });

  const create = useCreateTodo();
  const update = useUpdateTodo(todo?.id ?? "");
  const isPending = create.isPending || update.isPending;

  // Reset the form whenever the modal opens or the target todo changes.
  useEffect(() => {
    if (!open) return;
    reset(todo ? { title: todo.title, isCompleted: todo.isCompleted } : EMPTY);
  }, [open, todo, reset]);

  const onSubmit = (values: TodoSchema) => {
    if (isEdit) {
      update.mutate(values, {
        onSuccess: () => onClose(),
        onError: (error) => {
          if (error instanceof ApiError && error.isValidationError) {
            for (const [field, message] of Object.entries(error.toFieldErrors())) {
              setError(field as keyof TodoSchema, { message });
            }
          }
        },
      });
      return;
    }
    create.mutate(
      { title: values.title },
      {
        onSuccess: () => onClose(),
        onError: (error) => {
          if (error instanceof ApiError && error.isValidationError) {
            for (const [field, message] of Object.entries(error.toFieldErrors())) {
              setError(field as keyof TodoSchema, { message });
            }
          }
        },
      },
    );
  };

  return (
    <Modal
      open={open}
      onClose={onClose}
      title={isEdit ? "Edit todo" : "New todo"}
      description={isEdit ? "Update the todo's title or status." : "Add a todo to your list."}
      footer={
        <>
          <Button variant="outline" onClick={onClose} disabled={isPending}>
            Cancel
          </Button>
          <Button type="submit" form="todo-form" isLoading={isPending}>
            {isEdit ? "Save changes" : "Create todo"}
          </Button>
        </>
      }
    >
      <form id="todo-form" onSubmit={handleSubmit(onSubmit)} noValidate className="space-y-4">
        <FormField label="Title" htmlFor="title" error={errors.title?.message} required>
          <Input id="title" aria-invalid={!!errors.title} {...register("title")} />
        </FormField>

        {isEdit && (
          <label className="flex items-center gap-2 text-sm font-medium" htmlFor="isCompleted">
            <input
              id="isCompleted"
              type="checkbox"
              className="size-4 rounded border-input accent-primary"
              {...register("isCompleted")}
            />
            Completed
          </label>
        )}
      </form>
    </Modal>
  );
}
