using Microsoft.EntityFrameworkCore;

namespace buoi6.Models
{
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; }
        public int TotalPages { get; }
        public int TotalCount { get; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            TotalCount = count;
            TotalPages = count == 0 ? 1 : (int)Math.Ceiling(count / (double)pageSize);
            PageIndex = Math.Clamp(pageIndex, 1, TotalPages);

            AddRange(items);
        }

        public bool HasPreviousPage => PageIndex > 1;

        public bool HasNextPage => PageIndex < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var totalPages = count == 0 ? 1 : (int)Math.Ceiling(count / (double)pageSize);
            var clampedPageIndex = Math.Clamp(pageIndex, 1, totalPages);

            var items = await source
                .Skip((clampedPageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(items, count, clampedPageIndex, pageSize);
        }
    }
}
