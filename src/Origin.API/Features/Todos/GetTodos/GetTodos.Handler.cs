namespace Origin.API.Features.Todos.GetTodos;

public class GetTodosHandler(ApplicationDbContext dbContext) : IHandler
{
    public async Task<Result<PagedResponse<GetTodosResponse>>> HandleAsync(
        GetTodosRequest request,
        CancellationToken cancellationToken = default)
    {
        var page = PaginationDefaults.NormalizePage(request.Page);
        var pageSize = PaginationDefaults.NormalizePageSize(request.PageSize);

        var query = dbContext.Todos.AsNoTracking().OrderBy(t => t.CreatedOn);

        var totalCount = await query.CountAsync(cancellationToken);
        var todos = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var response = new PagedResponse<GetTodosResponse>(
            todos.Adapt<List<GetTodosResponse>>(),
            page,
            pageSize,
            totalCount);

        return Result.Success(response);
    }
}
