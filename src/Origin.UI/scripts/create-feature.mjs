#!/usr/bin/env node
/**
 * Scaffold a new feature slice with the standard FSA folder layout.
 *
 *   pnpm create:feature orders
 *
 * Creates src/features/orders/ with api/, hooks/, components/, pages/, types/,
 * validation/, permissions/ and a public barrel. Fill in the TODOs, then add the
 * routes to src/app/router.tsx and a nav entry to src/components/layout/nav-config.ts.
 */
import { mkdirSync, writeFileSync, existsSync } from "node:fs";
import { join } from "node:path";

const raw = process.argv[2];
if (!raw) {
  console.error("Usage: pnpm create:feature <name>   (e.g. pnpm create:feature orders)");
  process.exit(1);
}

const name = raw.toLowerCase().replace(/[^a-z0-9-]/g, "-");
const Pascal = name
  .split("-")
  .map((p) => p[0].toUpperCase() + p.slice(1))
  .join("");
// Singular-ish entity name for types (naive: strip a trailing "s").
const Entity = Pascal.endsWith("s") ? Pascal.slice(0, -1) : Pascal;

const root = join(process.cwd(), "src", "features", name);
if (existsSync(root)) {
  console.error(`Feature "${name}" already exists at ${root}`);
  process.exit(1);
}

const files = {
  [`types/${name}.types.ts`]: `import type { ListQueryParams } from "@/shared/api";

export interface ${Entity} {
  id: string;
  // TODO: add fields
}

export interface ${Entity}Payload {
  // TODO: fields accepted on create/update
}

export interface ${Entity}ListParams extends ListQueryParams {
  // TODO: feature-specific filters
}
`,

  [`validation/${name}.schema.ts`]: `import { z } from "zod";

export const ${name}Schema = z.object({
  // TODO: mirror ${Entity}Payload
});

export type ${Pascal}Schema = z.infer<typeof ${name}Schema>;
`,

  [`permissions/${name}.permissions.ts`]: `export const ${Pascal}Permissions = {
  Read: "${name}.read",
  Create: "${name}.create",
  Update: "${name}.update",
  Delete: "${name}.delete",
} as const;
`,

  [`api/${name}.api.ts`]: `import { http, type PagedResult } from "@/shared/api";
import type { ${Entity}, ${Entity}Payload, ${Entity}ListParams } from "../types/${name}.types";

const BASE = "/${name}";

export const ${name}Api = {
  list: (params: ${Entity}ListParams) => http.get<PagedResult<${Entity}>>(BASE, { params }),
  getById: (id: string) => http.get<${Entity}>(\`\${BASE}/\${id}\`),
  create: (payload: ${Entity}Payload) => http.post<${Entity}>(BASE, payload),
  update: (id: string, payload: ${Entity}Payload) => http.put<${Entity}>(\`\${BASE}/\${id}\`, payload),
  remove: (id: string) => http.del<void>(\`\${BASE}/\${id}\`),
};
`,

  [`hooks/${name}-keys.ts`]: `import { createQueryKeys } from "@/shared/api";

export const ${name}Keys = createQueryKeys("${name}");
`,

  [`hooks/index.ts`]: `export { ${name}Keys } from "./${name}-keys";
// TODO: export your query + mutation hooks
`,

  [`components/.gitkeep`]: "",

  [`pages/${name}-list-page.tsx`]: `export function ${Pascal}ListPage() {
  return <div className="p-4">TODO: ${Pascal} list</div>;
}
`,

  [`index.ts`]: `// Public API of the ${name} feature.
export { ${Pascal}ListPage } from "./pages/${name}-list-page";
export { ${Pascal}Permissions } from "./permissions/${name}.permissions";
export type { ${Entity} } from "./types/${name}.types";
`,
};

for (const [rel, content] of Object.entries(files)) {
  const full = join(root, rel);
  mkdirSync(join(full, ".."), { recursive: true });
  writeFileSync(full, content);
}

console.log(`✓ Created src/features/${name}/`);
console.log("Next steps:");
console.log(`  1. Fill in types, schema, api and hooks.`);
console.log(`  2. Add routes in src/app/router.tsx.`);
console.log(`  3. Add a nav entry in src/components/layout/nav-config.ts.`);
