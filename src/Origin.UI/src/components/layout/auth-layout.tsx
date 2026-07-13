import { Outlet } from "react-router-dom";
import { Boxes } from "lucide-react";
import { env } from "@/shared/config";

/** Split-panel shell for the public auth pages (login, forgot password). */
export function AuthLayout() {
  return (
    <div className="grid min-h-screen lg:grid-cols-2">
      {/* Brand panel */}
      <div className="relative hidden flex-col justify-between overflow-hidden bg-gradient-to-br from-primary via-primary/80 to-primary/50 p-12 text-primary-foreground lg:flex">
        <div className="flex items-center gap-2.5">
          <div className="flex size-9 items-center justify-center rounded-lg bg-white/15">
            <Boxes className="size-5" />
          </div>
          <span className="text-lg font-semibold">{env.appName}</span>
        </div>
        <div className="space-y-4">
          <h1 className="text-3xl font-semibold leading-tight">
            Stay on top of everything that needs doing.
          </h1>
          <p className="max-w-md text-primary-foreground/80">
            A focused todo workflow, organised as an independent feature slice on a
            production-ready React foundation.
          </p>
        </div>
        <p className="text-sm text-primary-foreground/60">
          © {new Date().getFullYear()} {env.appName}. Feature-Slice Architecture demo.
        </p>
      </div>

      {/* Form panel */}
      <div className="flex items-center justify-center bg-background p-6 sm:p-12">
        <div className="w-full max-w-sm">
          <Outlet />
        </div>
      </div>
    </div>
  );
}
