/**
 * Query-key factory. Each feature creates one namespaced instance
 * (`createQueryKeys("todos")`) and derives every key from it, so invalidation
 * stays consistent and typo-proof — never hand-write a `["todos", ...]` array.
 *
 * ```ts
 * const todoKeys = createQueryKeys("todos");
 * todoKeys.all            // ["todos"]
 * todoKeys.lists()        // ["todos", "list"]
 * todoKeys.list(params)   // ["todos", "list", params]
 * todoKeys.details()      // ["todos", "detail"]
 * todoKeys.detail(id)     // ["todos", "detail", id]
 * ```
 */
export function createQueryKeys<TNamespace extends string>(namespace: TNamespace) {
  const all = [namespace] as const;
  return {
    all,
    lists: () => [...all, "list"] as const,
    list: (params?: object) => [...all, "list", params ?? {}] as const,
    details: () => [...all, "detail"] as const,
    detail: (id: string | number) => [...all, "detail", id] as const,
  };
}

export type QueryKeys = ReturnType<typeof createQueryKeys>;
