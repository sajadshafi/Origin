import { http, delay } from "msw";
import { db } from "../db";
import { fail, LATENCY_MS, ok, url } from "../utils";
import { authUserId } from "./require-auth";

export const dashboardHandlers = [
  http.get(url("/dashboard/stats"), async ({ request }) => {
    await delay(LATENCY_MS);
    if (!authUserId(request)) return fail(401, "Unauthorized.");

    const completedCount = db.todos.filter((t) => t.isCompleted).length;
    // `db.todos` is unshifted on create, so the front of the array is the most recent.
    const recentTodos = db.todos
      .slice(0, 5)
      .map((t) => ({ id: t.id, title: t.title, isCompleted: t.isCompleted }));

    return ok({
      totalTodos: db.todos.length,
      completedCount,
      pendingCount: db.todos.length - completedCount,
      recentTodos,
    });
  }),
];
