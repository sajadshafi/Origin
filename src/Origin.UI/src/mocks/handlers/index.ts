import { authHandlers } from "./auth.handlers";
import { todoHandlers } from "./todos.handlers";
import { dashboardHandlers } from "./dashboard.handlers";

/** Every mock endpoint the app talks to, in one array for the MSW worker. */
export const handlers = [
  ...authHandlers,
  ...todoHandlers,
  ...dashboardHandlers,
];
