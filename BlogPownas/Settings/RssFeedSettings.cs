using System.ComponentModel.DataAnnotations;

namespace BlogPownas.Settings;

public sealed class RssFeedSettings
{
    [Range(1, int.MaxValue)]
    public int MaxItems { get; set; }

    public void Validate() => SettingsValidation.Validate(this);
}
