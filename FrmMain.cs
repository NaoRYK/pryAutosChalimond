using System;
using System.Drawing;
using System.Windows.Forms;
using pryAutosChalimond.Ui;
using pryAutosChalimond.Ui.Views;
using pryAutosChalimond.Data;

namespace pryAutosChalimond
{
    public partial class FrmMain : Form
    {
        private Button currentButton;
        private UserControl currentView;

        public FrmMain()
        {
            InitializeComponent();
            Theme.ApplyTo(this);
            InitializeDatabase();
            
            // Estilos del menú lateral
            pnlSidebar.BackColor = Theme.Primary;
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = Theme.FontTitle;
            
            // Cargar Dashboard por defecto
            LoadView(new DashboardView(), btnDashboard);
        }

        private void InitializeDatabase()
        {
            try
            {
                DbInitializer.EnsureCreatedAndUpToDate();
                DbInitializer.VerifyRuntimeCompatibility();
            }
            catch (Exception ex)
            {
                var rebuild = MessageBox.Show(
                    "Error al conectar o esquema incompatible.\n\n" + ex.Message + "\n\n¿Desea reconstruir la base de datos?",
                    "Error BD", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (rebuild == DialogResult.Yes)
                {
                    DbInitializer.RebuildDatabase();
                    DbInitializer.VerifyRuntimeCompatibility();
                    MessageBox.Show("Base de datos reconstruida.");
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void LoadView(UserControl view, Button senderButton)
        {
            // Resaltar botón activo
            if (currentButton != null)
            {
                currentButton.BackColor = Theme.Primary; // Color normal
                currentButton.Font = new Font(currentButton.Font, FontStyle.Regular);
            }
            currentButton = senderButton;
            currentButton.BackColor = Theme.ActiveMenu; // Color activo
            currentButton.Font = new Font(currentButton.Font, FontStyle.Bold);

            // Cambiar vista en el panel central
            pnlContent.Controls.Clear();
            currentView = view;
            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
        }

        private void btnDashboard_Click(object sender, EventArgs e) => LoadView(new DashboardView(), btnDashboard);
        private void btnFlota_Click(object sender, EventArgs e) => LoadView(new FlotaView(), btnFlota);
        private void btnClientes_Click(object sender, EventArgs e) => LoadView(new ClientesView(), btnClientes);
        private void btnAlquileres_Click(object sender, EventArgs e) => LoadView(new AlquileresView(), btnAlquileres);
        private void btnMantenimiento_Click(object sender, EventArgs e) => LoadView(new MantenimientoView(), btnMantenimiento);
    }
}
