public class PaginationMeta
{
    public int CurrentPage { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }


    public PaginationMeta(int currentPage, int pageSize, int totalItems)
    {
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalItems = totalItems;

        TotalPages =
            (int) Math.Ceiling(
                totalItems / (double)pageSize
            );
    }
}