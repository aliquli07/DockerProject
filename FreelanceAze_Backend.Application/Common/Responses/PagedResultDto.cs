namespace FreelanceAze_Backend.Application.Common.Responses;

public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public PaginationMetaDto Meta { get; set; } = new();

    public static PagedResultDto<T> Create(IEnumerable<T> items, int page, int pageSize, int total)
    {
        var safePage = page <= 0 ? 1 : page;
        var safePageSize = pageSize <= 0 ? 10 : pageSize;

        return new PagedResultDto<T>
        {
            Items = items.ToList(),
            Meta = new PaginationMetaDto
            {
                Page = safePage,
                PageSize = safePageSize,
                Total = total,
                TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)safePageSize))
            }
        };
    }
}

public class PaginationMetaDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int Total { get; set; }
    public int TotalPages { get; set; } = 1;
}
