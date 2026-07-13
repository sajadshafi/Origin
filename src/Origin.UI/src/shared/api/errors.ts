import { AxiosError } from "axios";

/**
 * The single error type the whole app catches. Every failed request — whether an
 * Axios transport failure, a backend 4xx/5xx, or an unexpected throw — is normalized
 * into an `ApiError` at the HTTP boundary (see `http.ts`), so callers never branch on
 * `axios.isAxiosError` in feature code.
 */
export class ApiError extends Error {
  readonly statusCode?: number;
  readonly data?: unknown;
  /** Field-level validation errors keyed by form field, when the backend supplies them. */
  readonly fieldErrors?: Record<string, string[]>;
  readonly isNetworkError: boolean;

  constructor(
    message: string,
    options: {
      statusCode?: number;
      data?: unknown;
      fieldErrors?: Record<string, string[]>;
      isNetworkError?: boolean;
      cause?: unknown;
    } = {},
  ) {
    super(message);
    this.name = "ApiError";
    this.statusCode = options.statusCode;
    this.data = options.data;
    this.fieldErrors = options.fieldErrors;
    this.isNetworkError = options.isNetworkError ?? false;
    if (options.cause !== undefined) {
      (this as { cause?: unknown }).cause = options.cause;
    }
    Object.setPrototypeOf(this, ApiError.prototype);
  }

  get isClientError(): boolean {
    return this.statusCode !== undefined && this.statusCode >= 400 && this.statusCode < 500;
  }

  get isServerError(): boolean {
    return this.statusCode !== undefined && this.statusCode >= 500;
  }

  get isValidationError(): boolean {
    return this.fieldErrors !== undefined && Object.keys(this.fieldErrors).length > 0;
  }

  /**
   * Flatten `{ email: ["taken"] }` → `{ email: "taken" }` for react-hook-form's
   * `setError`. Feature forms call this in a mutation's `onError`.
   */
  toFieldErrors(): Record<string, string> {
    const out: Record<string, string> = {};
    for (const [field, messages] of Object.entries(this.fieldErrors ?? {})) {
      if (messages?.[0]) out[field] = messages[0];
    }
    return out;
  }
}

const DB_ERROR_PATTERNS =
  /\b(sqlstate|sql syntax|constraint|duplicate (key|entry)|foreign key|violates|deadlock|transaction|rollback|column .+ does not exist|relation .+ does not exist|pg_|psycopg|sqlite|ORA-\d)\b/i;

const GENERIC_MESSAGE = "Something went wrong. Please try again.";

/**
 * Hide server-fault and DB-leak details behind a friendly message. The DB scrub is
 * scoped to non-4xx responses so legitimate 4xx validation copy (which may contain
 * words like "constraint") survives.
 */
export const sanitizeErrorMessage = (message: string, statusCode?: number): string => {
  if (statusCode !== undefined && statusCode >= 500) return GENERIC_MESSAGE;
  const isClient4xx = statusCode !== undefined && statusCode >= 400 && statusCode < 500;
  if (!isClient4xx && DB_ERROR_PATTERNS.test(message)) return GENERIC_MESSAGE;
  return message;
};

interface ErrorResponseBody {
  message?: unknown;
  title?: string;
  detail?: string;
  error?: string;
  errors?: Record<string, string[]>;
}

const extractRawMessage = (body: ErrorResponseBody | undefined): string | null => {
  if (typeof body?.message === "string") return body.message;
  if (typeof body?.detail === "string") return body.detail;
  if (typeof body?.title === "string") return body.title;
  return body?.error ?? null;
};

/** Convert ANY thrown value into a normalized `ApiError`. */
export const toApiError = (error: unknown): ApiError => {
  if (error instanceof ApiError) return error;

  if (error instanceof AxiosError) {
    const statusCode = error.response?.status;
    const body = error.response?.data as ErrorResponseBody | undefined;
    const rawMessage = extractRawMessage(body) || error.message || "An error occurred";

    return new ApiError(sanitizeErrorMessage(rawMessage, statusCode), {
      statusCode,
      data: error.response?.data,
      fieldErrors: body?.errors,
      isNetworkError: error.response === undefined,
      cause: error,
    });
  }

  return new ApiError(error instanceof Error ? error.message : "An error occurred", {
    cause: error,
  });
};
