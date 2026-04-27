using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using pryAutosChalimond.Data;
using pryAutosChalimond.Ui.Modals;

namespace pryAutosChalimond.Ui.Views
{
    public partial class FlotaView : UserControl
    {
        public FlotaView()
        {
            InitializeComponent();
            Theme.ApplyTo(this);
            Theme.StylePrimaryButton(btnNuevo);
            Theme.StyleSecondaryButton(btnRefrescar);
            ConfigureGrid();
            LoadData();
        }

        private void ConfigureGrid()
        {
            gridVehiculos.ReadOnly = true;
            gridVehiculos.AllowUserToAddRows = false;
            gridVehiculos.AllowUserToDeleteRows = false;
            gridVehiculos.MultiSelect = false;
            gridVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVehiculos.BackgroundColor = Color.White;
            gridVehiculos.BorderStyle = BorderStyle.FixedSingle;
            gridVehiculos.RowHeadersVisible = false;
            gridVehiculos.EnableHeadersVisualStyles = false;
            gridVehiculos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 246);
            gridVehiculos.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(20, 27, 43);
            gridVehiculos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gridVehiculos.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            gridVehiculos.DefaultCellStyle.BackColor = Color.White;
            gridVehiculos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 248, 252);
        }

        private void LoadData()
        {
            try
            {
                var dt = new DataTable();
                var cs = DbConfig.ConnectionString;
                using (var conn = new System.Data.OleDb.OleDbConnection(cs))
                using (var da = new System.Data.OleDb.OleDbDataAdapter(@"
                    SELECT v.VehiculoId, m.Nombre AS Marca, mo.Nombre AS Modelo, v.Patente, v.Anio, v.Color, v.Kilometraje, v.Estado, v.Activo
                    FROM (Vehiculos v
                    INNER JOIN Modelos mo ON v.ModeloId = mo.ModeloId)
                    INNER JOIN Marcas m ON mo.MarcaId = m.MarcaId
                    ORDER BY v.VehiculoId DESC", conn))
                {
                    da.Fill(dt);
                }
                gridVehiculos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar flota: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e) => LoadData();

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmVehiculoAM())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.gridVehiculos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridVehiculos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(183, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Gestión de Flota";
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(25, 65);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(120, 35);
            this.btnNuevo.TabIndex = 1;
            this.btnNuevo.Text = "+ Nuevo Vehículo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(160, 65);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(100, 35);
            this.btnRefrescar.TabIndex = 2;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // gridVehiculos
            // 
            this.gridVehiculos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridVehiculos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridVehiculos.Location = new System.Drawing.Point(25, 120);
            this.gridVehiculos.Name = "gridVehiculos";
            this.gridVehiculos.Size = new System.Drawing.Size(750, 350);
            this.gridVehiculos.TabIndex = 3;
            // 
            // FlotaView
            // 
            this.Controls.Add(this.gridVehiculos);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.lblTitle);
            this.Name = "FlotaView";
            this.Size = new System.Drawing.Size(800, 500);
            ((System.ComponentModel.ISupportInitialize)(this.gridVehiculos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.DataGridView gridVehiculos;
    }
}
