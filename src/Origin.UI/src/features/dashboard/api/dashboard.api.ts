import { http } from "@/shared/api";

export interface DashboardStats {
  totalTodos: number;
  completedCount: number;
  pendingCount: number;
  recentTodos: { id: string; title: string; isCompleted: boolean }[];
}

export const dashboardApi = {
  getStats: () => http.get<DashboardStats>("/dashboard/stats"),
};
