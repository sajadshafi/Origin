import { createBrowserRouter, Navigate } from "react-router-dom";
import { AuthLayout, ProtectedLayout } from "@/components/layout";
import { AUTH_PATHS, APP_PATHS, DEFAULT_AUTHENTICATED_ROUTE } from "@/shared/lib/routes";
import { LoginPage, ForgotPasswordPage } from "@/features/auth";
import { DashboardPage } from "@/features/dashboard";
import { TodoListPage } from "@/features/todos";
import { NotFoundPage } from "./not-found-page";

/**
 * Route tree. Two branches:
 *  - public `AuthLayout` for login / forgot-password,
 *  - `ProtectedLayout` (wrapped in AuthGuard) for the authenticated app.
 *
 * Each feature contributes its pages through its public barrel — routing is the
 * one place that stitches the independent slices together.
 */
export const router = createBrowserRouter([
  {
    element: <AuthLayout />,
    children: [
      { path: AUTH_PATHS.LOGIN, element: <LoginPage /> },
      { path: AUTH_PATHS.FORGOT_PASSWORD, element: <ForgotPasswordPage /> },
    ],
  },
  {
    element: <ProtectedLayout />,
    children: [
      { path: APP_PATHS.DASHBOARD, element: <DashboardPage /> },
      { path: APP_PATHS.TODOS, element: <TodoListPage /> },
    ],
  },
  { path: "/", element: <Navigate to={DEFAULT_AUTHENTICATED_ROUTE} replace /> },
  { path: "*", element: <NotFoundPage /> },
]);
