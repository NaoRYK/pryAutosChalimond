using System.Drawing;
using System.Windows.Forms;

namespace pryAutosChalimond.Ui.Dialogs
{
    internal sealed class TextInputDialog : Form
    {
        private readonly TextBox _tb;
        public string Value => _tb.Text;

        public TextInputDialog(string title, string label, string placeholder = "")
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Width = 420;
            Height = 190;

            var lbl = new Label
            {
                Text = label,
                Left = 16,
                Top = 16,
                Width = 360
            };

            _tb = new TextBox
            {
                Left = 16,
                Top = 44,
                Width = 372
            };

            if (!string.IsNullOrWhiteSpace(placeholder))
            {
                _tb.Text = placeholder;
                _tb.SelectAll();
            }

            var btnOk = new Button
            {
                Text = "Aceptar",
                DialogResult = DialogResult.OK,
                Left = 228,
                Width = 160,
                Top = 86
            };

            var btnCancel = new Button
            {
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Left = 16,
                Width = 160,
                Top = 86
            };

            Controls.Add(lbl);
            Controls.Add(_tb);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        }
    }
}

