import type { ComponentType } from "react";
import type { LucideProps } from "lucide-react";
import { cn } from "@/shared/lib/utils";
import { Card } from "./card";

interface StatCardProps {
  label: string;
  value: string | number;
  icon?: ComponentType<LucideProps>;
  /** e.g. "+12.5%" — colored green for positive, red for negative. */
  delta?: string;
  deltaDirection?: "up" | "down";
}

export function StatCard({ label, value, icon: Icon, delta, deltaDirection }: StatCardProps) {
  return (
    <Card className="p-5">
      <div className="flex items-start justify-between gap-4">
        <div className="min-w-0 space-y-1">
          <p className="truncate text-sm text-muted-foreground">{label}</p>
          <p className="text-2xl font-semibold tracking-tight">{value}</p>
          {delta && (
            <p
              className={cn(
                "text-xs font-medium",
                deltaDirection === "down" ? "text-destructive" : "text-success",
              )}
            >
              {delta}
            </p>
          )}
        </div>
        {Icon && (
          <div className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
            <Icon className="size-5" />
          </div>
        )}
      </div>
    </Card>
  );
}
