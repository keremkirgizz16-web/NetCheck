using NetCheck.Models;

namespace NetCheck.Helpers;

public static class Theme
{
    public static readonly Color Background = Color.FromArgb(11, 20, 38);
    public static readonly Color Sidebar = Color.FromArgb(7, 14, 28);
    public static readonly Color Card = Color.FromArgb(19, 33, 58);
    public static readonly Color CardAlt = Color.FromArgb(24, 41, 71);
    public static readonly Color Border = Color.FromArgb(37, 58, 94);
    public static readonly Color Accent = Color.FromArgb(47, 128, 237);
    public static readonly Color Text = Color.FromArgb(230, 237, 247);
    public static readonly Color Muted = Color.FromArgb(143, 163, 192);
    public static readonly Color Success = Color.FromArgb(46, 204, 113);
    public static readonly Color Warning = Color.FromArgb(242, 180, 65);
    public static readonly Color Danger = Color.FromArgb(235, 87, 87);

    public static Color ForStatus(TestStatus status) => status switch
    {
        TestStatus.Success => Success,
        TestStatus.Warning => Warning,
        _ => Danger
    };
}
