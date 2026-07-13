import { Loader2 } from "lucide-react";

/** Full-screen loader shown while the session is being restored. */
export function AuthSplash() {
  return (
    <div className="flex min-h-screen items-center justify-center bg-background">
      <div className="flex flex-col items-center gap-3 text-muted-foreground">
        <Loader2 className="size-6 animate-spin text-primary" />
        <p className="text-sm">Restoring your session…</p>
      </div>
    </div>
  );
}
