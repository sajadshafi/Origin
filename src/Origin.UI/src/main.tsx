import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import "./styles/globals.css";
import { App } from "./App";
import { env } from "./shared/config";

/**
 * Boot the app. When mocks are enabled the MSW worker is started first (and
 * awaited) so no request escapes to a real network before handlers are ready.
 */
async function bootstrap() {
  if (env.enableMocks) {
    const { startMockServer } = await import("./mocks/browser");
    await startMockServer();
  }

  createRoot(document.getElementById("root")!).render(
    <StrictMode>
      <App />
    </StrictMode>,
  );
}

void bootstrap();
