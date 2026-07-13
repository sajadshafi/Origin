import { z } from "zod";

/**
 * Single schema backing both create and edit forms. `isCompleted` is only rendered
 * (and only sent) in edit mode — create always starts a todo incomplete, matching
 * the backend's title-only `CreateTodoRequest`.
 */
export const todoSchema = z.object({
  title: z.string().min(2, "Title must be at least 2 characters").max(200),
  isCompleted: z.boolean(),
});

export type TodoSchema = z.infer<typeof todoSchema>;
