using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using pryAutosChalimond.Data;
using pryAutosChalimond.Ui.Modals;

namespace pryAutosChalimond.Ui.Views
{
    public partial class MantenimientoView : UserControl
    {
        public MantenimientoView()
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
            gridMantenimiento.ReadOnly = true;
            gridMantenimiento.AllowUserToAddRows = false;
            gridMantenimiento.AllowUserToDeleteRows = false;
            gridMantenimiento.MultiSelect = false;
            gridMantenimiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridMantenimiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridMantenimiento.BackgroundColor = Color.White;
            gridMantenimiento.BorderStyle = BorderStyle.FixedSingle;
            gridMantenimiento.RowHeadersVisible = false;
            gridMantenimiento.EnableHeadersVisualStyles = false;
            gridMantenimiento.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 246);
            gridMantenimiento.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(20, 27, 43);
            gridMantenimiento.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gridMantenimiento.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            gridMantenimiento.DefaultCellStyle.BackColor = Color.White;
            gridMantenimiento.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 248, 252);
        }

        private void LoadData()
        {
            try
            {
                var dt = new DataTable();
                var cs = DbConfig.ConnectionString;
                using (var conn = new System.Data.OleDb.OleDbConnection(cs))
                using (var da = new System.Data.OleDb.OleDbDataAdapter(@"
                    SELECT m.MantenimientoId, v.Patente, m.Tipo, m.FechaInicio, m.Descripcion, m.Costo, m.Estado
                    FROM Mantenimientos m
                    INNER JOIN Vehiculos v ON m.VehiculoId = v.VehiculoId
                    ORDER BY m.MantenimientoId DESC", conn))
                {
                    da.Fill(dt);
                }
                gridMantenimiento.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar mantenimientos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e) => LoadData();

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmMantenimientoAM())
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
            this.gridMantenimiento = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridMantenimiento)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Registro de Mantenimiento";
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(25, 65);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(160, 35);
            this.btnNuevo.TabIndex = 1;
            this.btnNuevo.Text = "+ Nuevo Mantenimiento";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(200, 65);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(100, 35);
            this.btnRefrescar.TabIndex = 2;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // gridMantenimiento
            // 
            this.gridMantenimiento.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridMantenimiento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMantenimiento.Location = new System.Drawing.Point(25, 120);
            this.gridMantenimiento.Name = "gridMantenimiento";
            this.gridMantenimiento.Size = new System.Drawing.Size(750, 350);
            this.gridMantenimiento.TabIndex = 3;
            // 
            // MantenimientoView
            // 
            this.Controls.Add(this.gridMantenimiento);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.lblTitle);
            this.Name = "MantenimientoView";
            this.Size = new System.Drawing.Size(800, 500);
            ((System.ComponentModel.ISupportInitialize)(this.gridMantenimiento)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.DataGridView gridMantenimiento;
    }
}
