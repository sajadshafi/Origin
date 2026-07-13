import { setupWorker } from "msw/browser";
import { handlers } from "./handlers";

export const worker = setupWorker(...handlers);

/**
 * Start the in-browser mock backend. Called from `main.tsx` before the app renders
 * when `VITE_ENABLE_MOCKS=true`. `onUnhandledRequest: "bypass"` lets static assets
 * and any un-mocked URLs pass through untouched.
 */
export async function startMockServer(): Promise<void> {
  await worker.start({
    onUnhandledRequest: "bypass",
    quiet: true,
  });

  console.info("[mocks] MSW mock backend is running. Sign in with admin@origin.dev / Password1!");
}
