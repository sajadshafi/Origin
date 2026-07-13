import type { HTMLAttributes, ReactNode } from "react";
import { cn } from "@/shared/lib/utils";

export function Card({ className, ...props }: HTMLAttributes<HTMLDivElement>) {
  return (
    <div
      className={cn("rounded-xl border border-border bg-card text-card-foreground shadow-sm", className)}
      {...props}
    />
  );
}

interface ContentCardProps extends Omit<HTMLAttributes<HTMLDivElement>, "title"> {
  title?: ReactNode;
  description?: ReactNode;
  /** Slot rendered on the right of the header (e.g. a filter or action button). */
  action?: ReactNode;
  /** Remove body padding — use when the body is a full-bleed table. */
  flush?: boolean;
}

/** The standard titled panel. Feature pages compose these instead of raw `Card`. */
export function ContentCard({
  title,
  description,
  action,
  flush,
  className,
  children,
  ...props
}: ContentCardProps) {
  return (
    <Card className={cn("flex flex-col", className)} {...props}>
      {(title || action) && (
        <div className="flex items-center justify-between gap-4 border-b border-border px-5 py-4">
          <div className="min-w-0">
            {title && <h3 className="truncate text-sm font-semibold">{title}</h3>}
            {description && (
              <p className="mt-0.5 truncate text-xs text-muted-foreground">{description}</p>
            )}
          </div>
          {action && <div className="shrink-0">{action}</div>}
        </div>
      )}
      <div className={cn(flush ? "" : "p-5", "flex-1")}>{children}</div>
    </Card>
  );
}
