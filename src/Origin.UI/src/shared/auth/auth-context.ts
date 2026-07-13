import { createContext } from "react";
import type { AuthUser } from "./types";

export interface AuthContextValue {
  user: AuthUser | null;
  isAuthenticated: boolean;
  /** True only during the initial session restore, so the shell can show a splash. */
  isLoading: boolean;
  setUser: (user: AuthUser | null) => void;
  /** Clears local session state and the query cache. Does not call the API. */
  clearSession: () => void;
}

export const AuthContext = createContext<AuthContextValue | null>(null);
