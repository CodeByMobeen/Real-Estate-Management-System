using MaterialSkin;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public static class ThemeSetup
{
    private static bool darkMode;

    public static void Apply(MaterialForm form)
    {
        MaterialSkinManager manager = MaterialSkinManager.Instance;
        manager.AddFormToManage(form);
        manager.Theme = Themes.LIGHT;
        manager.ColorScheme = LightScheme();
    }

    public static void ToggleTheme()
    {
        darkMode = !darkMode;
        MaterialSkinManager manager = MaterialSkinManager.Instance;
        manager.Theme = darkMode ? Themes.DARK : Themes.LIGHT;
        manager.ColorScheme = darkMode ? DarkScheme() : LightScheme();
    }

    private static ColorScheme LightScheme()
    {
        return new ColorScheme(
            Primary.Indigo900,
            Primary.Indigo800,
            Primary.Indigo100,
            Accent.Teal700,
            TextShade.WHITE);
    }

    private static ColorScheme DarkScheme()
    {
        return new ColorScheme(
            Primary.Green900,
            Primary.Green800,
            Primary.Green100,
            Accent.Teal400,
            TextShade.WHITE);
    }
}
