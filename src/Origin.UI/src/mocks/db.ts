import type { AuthUser } from "@/shared/auth";
import type { Todo } from "@/features/todos/types/todos.types";
import { randomId } from "./utils";

/**
 * In-memory database for the mock backend. Seeded once at import; mutated by the
 * handlers so create/update/delete persist for the lifetime of the tab.
 */

interface MockUser extends AuthUser {
  password: string;
}

// The real backend has no permission-code concept (role-only authorization - see
// Origin.Infrastructure.Authentication.PolicyNames), so the mock seed leaves
// `permissions` unset too, matching what `GET /auth/me` actually returns.
const users: MockUser[] = [
  {
    id: "usr_admin",
    firstName: "Ada",
    lastName: "Admin",
    email: "admin@origin.dev",
    password: "Password1!",
    roles: ["Admin"],
    avatarUrl: undefined,
  },
];

// Session state: bearer token → userId, and refresh token → userId.
const accessTokens = new Map<string, string>();
const refreshTokens = new Map<string, string>();

const TODO_TITLES = [
  "Write project proposal",
  "Review pull requests",
  "Plan sprint backlog",
  "Update onboarding docs",
  "Fix flaky integration test",
  "Renew SSL certificate",
  "Prepare demo for stakeholders",
  "Refactor auth token storage",
  "Reply to support tickets",
  "Audit unused dependencies",
  "Schedule 1:1s for next week",
  "Migrate seed data script",
  "Draft release notes",
  "Investigate slow query",
];

const todos: Todo[] = TODO_TITLES.map((title, i) => ({
  id: `todo_${i + 1}`,
  title,
  // Roughly a third done, in no particular order.
  isCompleted: i % 3 === 0,
}));

export const db = {
  users,
  accessTokens,
  refreshTokens,
  todos,
  newId: randomId,
  publicUser(user: MockUser): AuthUser {
    // Never leak the password to the client.
    const { password: _password, ...rest } = user;
    return rest;
  },
};
