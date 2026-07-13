import { Moon, Sun } from "lucide-react";
import { Button } from "@/shared/components/ui";
import { useTheme } from "@/shared/hooks";

export function ThemeToggle() {
  const { theme, toggle } = useTheme();
  return (
    <Button variant="ghost" size="icon" onClick={toggle} aria-label="Toggle theme">
      {theme === "dark" ? <Sun /> : <Moon />}
    </Button>
  );
}
