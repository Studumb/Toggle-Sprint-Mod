using I2.Loc;

namespace ToggleSprintMod;

internal class ModLocalization()
{
    public static void Register()
    {
        LocalizationManager.InitializeIfNeeded();
        var source = LocalizationManager.Sources[0];
        if (source.GetTermData("ToggleSprintLocalization") == null)
        {
            var term = source.AddTerm("ToggleSprintLocalization", eTermType.Text);
            for (int i = 0; i < source.mLanguages.Count; i++)
            {
                term.Languages[i] = source.mLanguages[i].Code switch
                {
                    "en-US" => "Toggle Sprint",
                    // Add more languages here
                    _ => "Toggle Sprint"
                };
            }
        }
    }
}