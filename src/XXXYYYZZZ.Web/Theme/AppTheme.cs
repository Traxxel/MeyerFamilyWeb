using MudBlazor;

namespace XXXYYYZZZ.Web.Theme;

public sealed class AppTheme
{
    public static MudTheme Default { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#9c2f24",
            Secondary = "#31525b",
            Tertiary = "#c08b5c",
            Background = "#f4efe6",
            Surface = "#fffaf2",
            AppbarBackground = "#fffaf2",
            AppbarText = "#2f241f",
            DrawerBackground = "#2f241f",
            DrawerText = "#f7efe2",
            DrawerIcon = "#d7b98d",
            TextPrimary = "#2f241f",
            TextSecondary = "#6b5a4f",
            ActionDefault = "#6b5a4f",
            ActionDisabled = "#b7a89b",
            Success = "#557c55",
            Warning = "#b9770e",
            Error = "#b23a2a",
            Info = "#31525b",
            LinesDefault = "#e8dccd",
            TableLines = "#eadfce",
            Divider = "#e2d3c2"
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "18px"
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = new[] { "Trebuchet MS", "Verdana", "sans-serif" }
            },
            H1 = new H1Typography
            {
                FontFamily = new[] { "Georgia", "Times New Roman", "serif" },
                FontWeight = "700",
                FontSize = "3.2rem",
                LineHeight = "1.05"
            },
            H2 = new H2Typography
            {
                FontFamily = new[] { "Georgia", "Times New Roman", "serif" },
                FontWeight = "700",
                FontSize = "2.4rem",
                LineHeight = "1.1"
            },
            H3 = new H3Typography
            {
                FontFamily = new[] { "Georgia", "Times New Roman", "serif" },
                FontWeight = "700"
            },
            Button = new ButtonTypography
            {
                FontFamily = new[] { "Trebuchet MS", "Verdana", "sans-serif" },
                FontWeight = "700",
                TextTransform = "none"
            }
        }
    };
}
