import { z } from "zod";

/**
 * Validated environment configuration.
 *
 * Never read `import.meta.env` directly in app code — import `env` from here.
 * The schema is parsed once at module load; a missing/invalid variable throws
 * immediately at startup instead of surfacing as a confusing runtime bug later.
 */
const envSchema = z.object({
  VITE_API_URL: z.string().url(),
  VITE_APP_NAME: z.string().min(1).default("Origin"),
  VITE_ENABLE_MOCKS: z
    .enum(["true", "false"])
    .default("false")
    .transform((v) => v === "true"),
});

const parsed = envSchema.safeParse(import.meta.env);

if (!parsed.success) {
  const issues = parsed.error.issues.map((i) => `  - ${i.path.join(".")}: ${i.message}`).join("\n");
  throw new Error(`Invalid environment configuration:\n${issues}`);
}

export const env = {
  apiUrl: parsed.data.VITE_API_URL,
  appName: parsed.data.VITE_APP_NAME,
  enableMocks: parsed.data.VITE_ENABLE_MOCKS,
  isDev: import.meta.env.DEV,
  isProd: import.meta.env.PROD,
} as const;

export type Env = typeof env;
