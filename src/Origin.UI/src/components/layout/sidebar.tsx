import { NavLink } from "react-router-dom";
import { Boxes } from "lucide-react";
import { env } from "@/shared/config";
import { useHasAnyPermission } from "@/shared/auth";
import { cn } from "@/shared/lib/utils";
import { NAV_ITEMS, type NavItem } from "./nav-config";

function SidebarLink({ item }: { item: NavItem }) {
  const allowed = useHasAnyPermission(...(item.permissions ?? []));
  if (item.permissions && !allowed) return null;

  const Icon = item.icon;
  return (
    <NavLink
      to={item.to}
      className={({ isActive }) =>
        cn(
          "flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium transition-colors",
          isActive
            ? "bg-primary/10 text-primary"
            : "text-muted-foreground hover:bg-accent hover:text-foreground",
        )
      }
    >
      <Icon className="size-[18px] shrink-0" />
      {item.label}
    </NavLink>
  );
}

export function Sidebar() {
  return (
    <aside className="hidden w-64 shrink-0 flex-col border-r border-sidebar-border bg-sidebar md:flex">
      {/* The one place a gradient is allowed — the brand header. */}
      <div className="flex h-16 items-center gap-2.5 border-b border-sidebar-border px-5">
        <div className="flex size-8 items-center justify-center rounded-lg bg-gradient-to-br from-primary to-primary/60 text-primary-foreground">
          <Boxes className="size-5" />
        </div>
        <span className="truncate font-semibold">{env.appName}</span>
      </div>

      <nav className="flex-1 space-y-1 p-3">
        {NAV_ITEMS.map((item) => (
          <SidebarLink key={item.to} item={item} />
        ))}
      </nav>

      <div className="border-t border-sidebar-border p-3 text-xs text-muted-foreground">
        FSA Template · v1.0
      </div>
    </aside>
  );
}
