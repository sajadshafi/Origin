/**
 * Wire-format contracts shared by every feature's API module. These mirror the
 * real backend (`Origin.API`) exactly - see `Origin.SharedKernel.Pagination.PagedResponse<T>`
 * and `Origin.API.Extensions.ResultExtensions.ToProblem()` for the server-side source of
 * truth. The backend has **no success envelope** - a successful response body IS the
 * value (`TypedResults.Ok(result.Value)` / `Created(...)`), never wrapped in
 * `{ message, data }`. Only failures have a shape (`ProblemDetails`/`ValidationProblemDetails`,
 * handled in `errors.ts`).
 */

/** Paged list envelope returned by every listing endpoint (`PagedResponse<T>`). */
export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export type SortDirection = "asc" | "desc";

/**
 * Query params every listing endpoint accepts. Feature-specific filters extend this.
 * `useTableQueryState().apiParams` produces exactly this shape.
 */
export interface ListQueryParams {
  page?: number;
  pageSize?: number;
  searchText?: string;
  sortBy?: string;
  sortDirection?: SortDirection;
}

/**
 * The token set returned by `POST /auth/login` and `POST /auth/refresh`
 * (`LoginResponse`/`RefreshTokenResponse` - both `{ accessToken, refreshToken,
 * accessTokenExpiration, refreshTokenExpiration }`). Login does NOT return the user -
 * fetch it separately via `GET /auth/me` (see `shared/auth/session-api.ts`).
 */
export interface AuthTokens {
  accessToken: string;
  refreshToken: string;
  /** ISO timestamp when the access token expires. */
  accessTokenExpiration: string;
  /** ISO timestamp when the refresh token expires. */
  refreshTokenExpiration: string;
}
