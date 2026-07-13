import { Link } from "react-router-dom";
import { buttonVariants } from "@/shared/components/ui";
import { DEFAULT_AUTHENTICATED_ROUTE } from "@/shared/lib/routes";

export function NotFoundPage() {
  return (
    <div className="flex min-h-screen flex-col items-center justify-center gap-4 bg-background p-6 text-center">
      <p className="text-6xl font-bold text-primary">404</p>
      <div className="space-y-1">
        <h1 className="text-xl font-semibold">Page not found</h1>
        <p className="text-sm text-muted-foreground">
          The page you're looking for doesn't exist or has moved.
        </p>
      </div>
      <Link to={DEFAULT_AUTHENTICATED_ROUTE} className={buttonVariants()}>
        Go to dashboard
      </Link>
    </div>
  );
}
