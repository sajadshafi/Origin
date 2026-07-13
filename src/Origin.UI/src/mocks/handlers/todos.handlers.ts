import { http, delay } from "msw";
import type { TodoCreatePayload, TodoUpdatePayload } from "@/features/todos/types/todos.types";
import { db } from "../db";
import { fail, LATENCY_MS, ok, paginate, readListParams, sortBy, url } from "../utils";
import { authUserId } from "./require-auth";

export const todoHandlers = [
  http.get(url("/todos"), async ({ request }) => {
    await delay(LATENCY_MS);
    if (!authUserId(request)) return fail(401, "Unauthorized.");

    const { page, pageSize, searchText, sortBy: field, sortDirection, getFilter } =
      readListParams(request);

    let items = [...db.todos];
    if (searchText) {
      items = items.filter((t) => t.title.toLowerCase().includes(searchText));
    }
    const status = getFilter("status");
    if (status === "completed") items = items.filter((t) => t.isCompleted);
    if (status === "pending") items = items.filter((t) => !t.isCompleted);

    items = sortBy(items, field, sortDirection);
    return ok(paginate({ items, page, pageSize }));
  }),

  http.get(url("/todos/:id"), async ({ request, params }) => {
    await delay(LATENCY_MS);
    if (!authUserId(request)) return fail(401, "Unauthorized.");
    const todo = db.todos.find((t) => t.id === params.id);
    if (!todo) return fail(404, "Todo not found.");
    return ok(todo);
  }),

  http.post(url("/todos"), async ({ request }) => {
    await delay(LATENCY_MS);
    if (!authUserId(request)) return fail(401, "Unauthorized.");
    const payload = (await request.json()) as TodoCreatePayload;

    if (!payload.title || payload.title.trim().length < 2) {
      return fail(422, "Validation failed.", { title: ["Title must be at least 2 characters."] });
    }

    const todo = {
      id: db.newId("todo_"),
      title: payload.title,
      isCompleted: false,
    };
    db.todos.unshift(todo);
    return ok(todo, "Todo created", 201);
  }),

  http.put(url("/todos/:id"), async ({ request, params }) => {
    await delay(LATENCY_MS);
    if (!authUserId(request)) return fail(401, "Unauthorized.");
    const index = db.todos.findIndex((t) => t.id === params.id);
    if (index === -1) return fail(404, "Todo not found.");
    const payload = (await request.json()) as TodoUpdatePayload;

    if (!payload.title || payload.title.trim().length < 2) {
      return fail(422, "Validation failed.", { title: ["Title must be at least 2 characters."] });
    }

    const updated = { ...db.todos[index], title: payload.title, isCompleted: payload.isCompleted };
    db.todos[index] = updated;
    return ok(updated, "Todo updated");
  }),

  http.delete(url("/todos/:id"), async ({ request, params }) => {
    await delay(LATENCY_MS);
    if (!authUserId(request)) return fail(401, "Unauthorized.");
    const index = db.todos.findIndex((t) => t.id === params.id);
    if (index === -1) return fail(404, "Todo not found.");
    db.todos.splice(index, 1);
    return ok(null, "Todo deleted", 204);
  }),
];
