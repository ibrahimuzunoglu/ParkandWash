using System.Drawing;

namespace ParkAndWash.Common;

public static class Theme
{
    public const int MainWidth = 1200;
    public const int MainHeight = 750;
    public const string FontName = "Segoe UI";
    public const float NormalFontSize = 11F;
    public const float TitleFontSize = 20F;

    public static readonly Color Primary = Color.FromArgb(23, 37, 84);
    public static readonly Color Button = Color.FromArgb(37, 99, 235);
    public static readonly Color Background = Color.FromArgb(241, 245, 249);
    public static readonly Color Available = Color.FromArgb(34, 197, 94);
    public static readonly Color Occupied = Color.FromArgb(239, 68, 68);
    public static readonly Color Waiting = Color.FromArgb(245, 158, 11);
    public static readonly Color White = Color.White;
}
