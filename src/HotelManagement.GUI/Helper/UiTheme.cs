using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement.GUI.Helper
{
    public static class UiTheme
    {
        // Grand Horizon Hotel Palette (Charcoal + Champagne Gold + Emerald Teal + Warm Ivory)
        public static readonly Color CharcoalDark = Color.FromArgb(28, 37, 48);      // #1C2530
        public static readonly Color CharcoalSidebar = Color.FromArgb(35, 45, 59);   // #232D3B
        public static readonly Color CharcoalHover = Color.FromArgb(49, 62, 80);     // #313E50
        public static readonly Color ChampagneGold = Color.FromArgb(201, 158, 70);   // #C99E46
        public static readonly Color GoldButton = Color.FromArgb(180, 134, 45);      // #B4862D
        public static readonly Color GoldButtonHover = Color.FromArgb(199, 151, 56); // #C79738
        public static readonly Color EmeraldPrimary = Color.FromArgb(15, 118, 110);  // #0F766E
        public static readonly Color EmeraldHover = Color.FromArgb(17, 138, 128);
        public static readonly Color WarmCanvas = Color.FromArgb(245, 243, 238);     // #F5F3EE
        public static readonly Color CardBorder = Color.FromArgb(226, 221, 211);     // #E2DDD3
        public static readonly Color SlateText = Color.FromArgb(31, 41, 55);         // #1F2937
        public static readonly Color MutedText = Color.FromArgb(107, 114, 128);      // #6B7280

        public static Label CreatePageTitle(string text, int x = 16, int y = 16) => new()
        {
            Text = text,
            Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
            ForeColor = CharcoalDark,
            Location = new Point(x, y),
            AutoSize = true,
            UseMnemonic = false
        };

        public static Panel CreateGoldAccentLine() => new()
        {
            Dock = DockStyle.Bottom,
            Height = 3,
            BackColor = ChampagneGold
        };
    }
}
