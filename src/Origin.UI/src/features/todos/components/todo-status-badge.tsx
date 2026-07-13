import { Badge } from "@/shared/components/ui";

export function TodoStatusBadge({ isCompleted }: { isCompleted: boolean }) {
  return <Badge variant={isCompleted ? "success" : "warning"}>{isCompleted ? "Completed" : "Pending"}</Badge>;
}
