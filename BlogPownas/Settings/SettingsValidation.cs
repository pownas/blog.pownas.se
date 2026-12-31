using System.ComponentModel.DataAnnotations;

namespace BlogPownas.Settings;

internal static class SettingsValidation
{
    public static void Validate(object settings) =>
        Validator.ValidateObject(settings, new ValidationContext(settings), validateAllProperties: true);
}
