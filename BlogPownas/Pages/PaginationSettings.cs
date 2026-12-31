namespace BlogPownas.Pages;

public sealed class PaginationSettings
{
    public PaginationSettings(int pageSize, int maximumVisiblePageNumbers)
    {
        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be at least 1.");

        if (maximumVisiblePageNumbers < 3)
            throw new ArgumentOutOfRangeException(nameof(maximumVisiblePageNumbers), "At least 3 page numbers must be visible.");

        PageSize = pageSize;
        MaximumVisiblePageNumbers = maximumVisiblePageNumbers;
    }

    public int PageSize { get; }

    public int MaximumVisiblePageNumbers { get; }
}
