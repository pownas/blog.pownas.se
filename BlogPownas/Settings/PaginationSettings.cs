using System.ComponentModel.DataAnnotations;

namespace BlogPownas.Settings;

public sealed class PaginationSettings
{
    [Range(1, int.MaxValue)]
    public int PageSize { get; set; }

    [Range(3, int.MaxValue)]
    public int MaximumVisiblePageNumbers { get; set; }

    [Range(0, int.MaxValue)]
    public int MobilePageNumberRadius { get; set; } = -1;

    public void Validate() => SettingsValidation.Validate(this);
}
