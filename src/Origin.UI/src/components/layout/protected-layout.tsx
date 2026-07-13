import { Outlet } from "react-router-dom";
import { AuthGuard } from "@/shared/auth";
import { Sidebar } from "./sidebar";
import { Header } from "./header";

/**
 * Shell for every authenticated route: sidebar + header + the routed page.
 * Wrapped in `AuthGuard`, so unauthenticated users never see it. The `min-w-0`
 * on the content column lets wide tables scroll inside their own container instead
 * of pushing the whole page wider.
 */
export function ProtectedLayout() {
  return (
    <AuthGuard>
      <div className="flex min-h-screen bg-background">
        <Sidebar />
        <div className="flex min-w-0 flex-1 flex-col">
          <Header />
          <main className="flex-1 p-4 sm:p-6">
            <div className="mx-auto w-full max-w-7xl animate-[fade-in_0.2s_ease-out]">
              <Outlet />
            </div>
          </main>
        </div>
      </div>
    </AuthGuard>
  );
}
