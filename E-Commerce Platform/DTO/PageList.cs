using Microsoft.EntityFrameworkCore;

public class PageList<T>
{
    private PageList(List<T> items, int page, int pageSize, int totalCount)
    {
        this.Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public List<T> Items { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public bool HasNextPage => TotalCount > PageSize * Page;
    public bool HasPreviousPage => Page > 1;


    public static async Task<PageList<T>> CreateAsync(IQueryable<T> query, int pageNumber, int pageSize)
    {
        int totalItems = await query.CountAsync();
        List<T> queryRes = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PageList<T>(queryRes, pageNumber, pageSize, totalItems);
    }

}