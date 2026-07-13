import { CheckCircle2, Circle, ListChecks, TrendingUp } from "lucide-react";
import {
  ContentCard,
  DataTable,
  PageHeader,
  Skeleton,
  StatCard,
  type ColumnDef,
} from "@/shared/components/ui";
import { useAuth } from "@/shared/auth";
import { useDashboardStats } from "../hooks/use-dashboard-stats";
import type { DashboardStats } from "../api/dashboard.api";
import { TodoStatusBadge } from "@/features/todos";

type RecentTodo = DashboardStats["recentTodos"][number];

export function DashboardPage() {
  const { user } = useAuth();
  const { data, isLoading } = useDashboardStats();

  const completionRate =
    data && data.totalTodos > 0 ? Math.round((data.completedCount / data.totalTodos) * 100) : 0;

  const columns: ColumnDef<RecentTodo>[] = [
    {
      id: "title",
      header: "Title",
      cell: (t) => <span className="font-medium">{t.title}</span>,
    },
    { id: "status", header: "Status", cell: (t) => <TodoStatusBadge isCompleted={t.isCompleted} /> },
  ];

  return (
    <div className="space-y-6">
      <PageHeader
        title={`Welcome back, ${user?.firstName ?? "there"}`}
        description="Here's what's on your todo list today."
      />

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {isLoading || !data ? (
          [0, 1, 2, 3].map((i) => <Skeleton key={i} className="h-28" />)
        ) : (
          <>
            <StatCard label="Total todos" value={data.totalTodos} icon={ListChecks} />
            <StatCard label="Completed" value={data.completedCount} icon={CheckCircle2} />
            <StatCard
              label="Pending"
              value={data.pendingCount}
              icon={Circle}
              delta={data.pendingCount > 0 ? "Needs attention" : "All caught up"}
              deltaDirection={data.pendingCount > 0 ? "down" : "up"}
            />
            <StatCard label="Completion rate" value={`${completionRate}%`} icon={TrendingUp} />
          </>
        )}
      </div>

      <ContentCard title="Recently added todos" flush>
        <DataTable
          columns={columns}
          data={data?.recentTodos}
          rowKey={(t) => t.id}
          isLoading={isLoading}
          skeletonRows={5}
          emptyMessage="No todos yet."
        />
      </ContentCard>
    </div>
  );
}
