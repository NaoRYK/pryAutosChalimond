using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using pryAutosChalimond.Data;
using pryAutosChalimond.Ui.Modals;

namespace pryAutosChalimond.Ui.Views
{
    public partial class AlquileresView : UserControl
    {
        public AlquileresView()
        {
            InitializeComponent();
            Theme.ApplyTo(this);
            Theme.StylePrimaryButton(btnNuevo);
            Theme.StyleSecondaryButton(btnRefrescar);
            Theme.StyleSecondaryButton(btnIniciar);
            Theme.StyleSecondaryButton(btnRegistrarPago);
            Theme.StyleSecondaryButton(btnCerrar);
            ConfigureGrid();
            LoadData();
        }

        private void ConfigureGrid()
        {
            gridAlquileres.ReadOnly = true;
            gridAlquileres.AllowUserToAddRows = false;
            gridAlquileres.AllowUserToDeleteRows = false;
            gridAlquileres.MultiSelect = false;
            gridAlquileres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAlquileres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAlquileres.BackgroundColor = Color.White;
            gridAlquileres.BorderStyle = BorderStyle.FixedSingle;
            gridAlquileres.RowHeadersVisible = false;
            gridAlquileres.EnableHeadersVisualStyles = false;
            gridAlquileres.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 246);
            gridAlquileres.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(20, 27, 43);
            gridAlquileres.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            gridAlquileres.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            gridAlquileres.DefaultCellStyle.BackColor = Color.White;
            gridAlquileres.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 248, 252);
        }

        private void LoadData()
        {
            try
            {
                var dt = new DataTable();
                var cs = DbConfig.ConnectionString;
                using (var conn = new System.Data.OleDb.OleDbConnection(cs))
                using (var da = new System.Data.OleDb.OleDbDataAdapter(@"
                    SELECT a.AlquilerId, a.Estado, a.FechaInicioPlan, a.FechaFinPlan, 
                           v.Patente, p.Apellidos + ', ' + p.Nombres AS ClienteChofer,
                           a.TotalEstimado
                    FROM (Alquileres a
                    INNER JOIN Vehiculos v ON a.VehiculoId = v.VehiculoId)
                    INNER JOIN Personas p ON a.PersonaId = p.PersonaId
                    ORDER BY a.AlquilerId DESC", conn))
                {
                    da.Fill(dt);
                }
                gridAlquileres.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar alquileres: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e) => LoadData();

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmAlquilerAM())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private int? GetSelectedId()
        {
            if (gridAlquileres.CurrentRow == null || gridAlquileres.CurrentRow.Cells["AlquilerId"].Value == null) return null;
            return Convert.ToInt32(gridAlquileres.CurrentRow.Cells["AlquilerId"].Value);
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id == null) return;
            
            try
            {
                var cs = DbConfig.ConnectionString;
                var estadoActual = Convert.ToString(OleDbHelper.ExecuteScalar(cs, "SELECT Estado FROM Alquileres WHERE AlquilerId = ?", new object[] { id.Value }));
                if (estadoActual != "BORRADOR")
                {
                    MessageBox.Show("Solo se pueden iniciar alquileres en BORRADOR.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OleDbHelper.ExecuteNonQuery(cs, 
                    "UPDATE Alquileres SET Estado = 'ACTIVO', FechaInicioReal = ? WHERE AlquilerId = ?", 
                    new object[] { DateTime.Now, id.Value });
                MessageBox.Show("Alquiler iniciado. Vehículo entregado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id == null) return;

            using (var frm = new FrmPagoAM(id.Value))
            {
                frm.ShowDialog();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id == null) return;

            try
            {
                var cs = DbConfig.ConnectionString;
                var estadoActual = Convert.ToString(OleDbHelper.ExecuteScalar(cs, "SELECT Estado FROM Alquileres WHERE AlquilerId = ?", new object[] { id.Value }));
                if (estadoActual != "ACTIVO")
                {
                    MessageBox.Show("Solo se pueden cerrar alquileres ACTIVOS.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("¿Registrar devolución y cerrar alquiler?", "Cerrar Alquiler", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    OleDbHelper.ExecuteNonQuery(cs, 
                        "UPDATE Alquileres SET Estado = 'CERRADO', FechaFinReal = ? WHERE AlquilerId = ?", 
                        new object[] { DateTime.Now, id.Value });
                    
                    var vehiculoId = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT VehiculoId FROM Alquileres WHERE AlquilerId = ?", new object[] { id.Value }));
                    OleDbHelper.ExecuteNonQuery(cs, "UPDATE Vehiculos SET Estado = 'DISPONIBLE' WHERE VehiculoId = ?", new object[] { vehiculoId });
                    
                    MessageBox.Show("Alquiler cerrado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnRegistrarPago = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.gridAlquileres = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridAlquileres)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Gestión de Alquileres";
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(25, 65);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(120, 35);
            this.btnNuevo.TabIndex = 1;
            this.btnNuevo.Text = "+ Nuevo Alquiler";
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
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(270, 65);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(120, 35);
            this.btnIniciar.TabIndex = 3;
            this.btnIniciar.Text = "Iniciar (Entregar)";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnRegistrarPago
            // 
            this.btnRegistrarPago.Location = new System.Drawing.Point(400, 65);
            this.btnRegistrarPago.Name = "btnRegistrarPago";
            this.btnRegistrarPago.Size = new System.Drawing.Size(120, 35);
            this.btnRegistrarPago.TabIndex = 4;
            this.btnRegistrarPago.Text = "Registrar Pago";
            this.btnRegistrarPago.UseVisualStyleBackColor = true;
            this.btnRegistrarPago.Click += new System.EventHandler(this.btnRegistrarPago_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(530, 65);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(120, 35);
            this.btnCerrar.TabIndex = 5;
            this.btnCerrar.Text = "Cerrar Alquiler";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // gridAlquileres
            // 
            this.gridAlquileres.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridAlquileres.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAlquileres.Location = new System.Drawing.Point(25, 120);
            this.gridAlquileres.Name = "gridAlquileres";
            this.gridAlquileres.Size = new System.Drawing.Size(750, 350);
            this.gridAlquileres.TabIndex = 6;
            // 
            // AlquileresView
            // 
            this.Controls.Add(this.gridAlquileres);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnRegistrarPago);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnRefrescar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.lblTitle);
            this.Name = "AlquileresView";
            this.Size = new System.Drawing.Size(800, 500);
            ((System.ComponentModel.ISupportInitialize)(this.gridAlquileres)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnRegistrarPago;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.DataGridView gridAlquileres;
    }
}
