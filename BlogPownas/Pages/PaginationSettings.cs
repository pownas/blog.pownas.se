namespace BlogPownas.Pages;

public sealed class PaginationSettings
{
    public PaginationSettings(int pageSize, int maximumVisiblePageNumbers, int mobilePageNumberRadius)
    {
        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be at least 1.");

        if (maximumVisiblePageNumbers < 3)
            throw new ArgumentOutOfRangeException(nameof(maximumVisiblePageNumbers), "At least 3 page numbers must be visible.");

        if (mobilePageNumberRadius < 0)
            throw new ArgumentOutOfRangeException(nameof(mobilePageNumberRadius), "Mobile page number radius cannot be negative.");

        PageSize = pageSize;
        MaximumVisiblePageNumbers = maximumVisiblePageNumbers;
        MobilePageNumberRadius = mobilePageNumberRadius;
    }

    public int PageSize { get; }

    public int MaximumVisiblePageNumbers { get; }

    public int MobilePageNumberRadius { get; }
}
