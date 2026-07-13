import { useState, type ReactNode } from "react";
import { QueryClientProvider } from "@tanstack/react-query";
import { ReactQueryDevtools } from "@tanstack/react-query-devtools";
import { Toaster } from "sonner";
import { createQueryClient } from "@/shared/api";
import { AuthProvider } from "@/shared/auth";

/**
 * Global provider stack. Order matters: QueryClient must wrap AuthProvider because
 * the auth session restore (`/auth/me`) runs through react-query.
 */
export function AppProviders({ children }: { children: ReactNode }) {
  // Lazily created once per app instance so it survives re-renders.
  const [queryClient] = useState(() => createQueryClient());

  return (
    <QueryClientProvider client={queryClient}>
      <AuthProvider>{children}</AuthProvider>
      <Toaster position="top-right" richColors closeButton />
      {import.meta.env.DEV && <ReactQueryDevtools initialIsOpen={false} />}
    </QueryClientProvider>
  );
}
