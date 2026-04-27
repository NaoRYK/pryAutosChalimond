using System.Drawing;
using System.Windows.Forms;

namespace pryAutosChalimond.Ui
{
    internal static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(245, 247, 250);
        public static readonly Color Panel = Color.White;
        public static readonly Color Border = Color.FromArgb(220, 226, 235);
        public static readonly Color Primary = Color.FromArgb(22, 101, 216);
        public static readonly Color ActiveMenu = Color.FromArgb(17, 82, 178); // Oscuro para botón activo
        public static readonly Color Text = Color.FromArgb(20, 27, 43);
        public static readonly Color Muted = Color.FromArgb(90, 102, 122);
        public static readonly Color Success = Color.FromArgb(34, 197, 94);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);

        public static Font FontBase => new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        public static Font FontTitle => new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        public static Font FontKpi => new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);

        public static void ApplyTo(Control control)
        {
            control.Font = FontBase;
            control.BackColor = Bg;
        }

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Border;
            btn.BackColor = Panel;
            btn.ForeColor = Text;
        }
    }
}

