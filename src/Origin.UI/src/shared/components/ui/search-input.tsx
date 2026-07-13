import { useEffect, useState } from "react";
import { Search, X } from "lucide-react";
import { useDebounce } from "@/shared/hooks";
import { cn } from "@/shared/lib/utils";
import { Input } from "./input";

interface SearchInputProps {
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  className?: string;
  debounceMs?: number;
}

/**
 * Debounced search box. Holds the keystroke buffer locally and only pushes the
 * committed value upward after `debounceMs`, so listing pages don't refetch on
 * every character.
 */
export function SearchInput({
  value,
  onChange,
  placeholder = "Search…",
  className,
  debounceMs = 350,
}: SearchInputProps) {
  const [buffer, setBuffer] = useState(value);
  const debounced = useDebounce(buffer, debounceMs);

  useEffect(() => {
    if (debounced !== value) onChange(debounced);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [debounced]);

  // Keep the buffer in sync when the URL value is cleared externally.
  useEffect(() => setBuffer(value), [value]);

  return (
    <div className={cn("relative", className)}>
      <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
      <Input
        value={buffer}
        onChange={(e) => setBuffer(e.target.value)}
        placeholder={placeholder}
        className="pl-9 pr-9"
      />
      {buffer && (
        <button
          type="button"
          onClick={() => setBuffer("")}
          className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
          aria-label="Clear search"
        >
          <X className="size-4" />
        </button>
      )}
    </div>
  );
}
