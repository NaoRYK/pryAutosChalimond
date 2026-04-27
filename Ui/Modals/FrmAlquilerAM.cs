using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using pryAutosChalimond.Data;
using pryAutosChalimond.Ui;

namespace pryAutosChalimond.Ui.Modals
{
    public partial class FrmAlquilerAM : Form
    {
        public FrmAlquilerAM()
        {
            InitializeComponent();
            Theme.ApplyTo(this);
            Theme.StylePrimaryButton(btnGuardar);
            Theme.StyleSecondaryButton(btnCancelar);
            LoadCombos();
        }

        private void LoadCombos()
        {
            try
            {
                var cs = DbConfig.ConnectionString;
                
                // Vehículos disponibles
                var dtVehiculos = new DataTable();
                using (var conn = new System.Data.OleDb.OleDbConnection(cs))
                using (var da = new System.Data.OleDb.OleDbDataAdapter("SELECT VehiculoId, Patente FROM Vehiculos WHERE Estado = 'DISPONIBLE' AND Activo = True", conn))
                    da.Fill(dtVehiculos);
                
                cmbVehiculo.DataSource = dtVehiculos;
                cmbVehiculo.DisplayMember = "Patente";
                cmbVehiculo.ValueMember = "VehiculoId";
                cmbVehiculo.SelectedIndex = -1;

                // Clientes
                var dtClientes = new DataTable();
                using (var conn = new System.Data.OleDb.OleDbConnection(cs))
                using (var da = new System.Data.OleDb.OleDbDataAdapter("SELECT PersonaId, Apellidos + ', ' + Nombres AS NombreCompleto FROM Personas WHERE Activo = True", conn))
                    da.Fill(dtClientes);

                cmbCliente.DataSource = dtClientes;
                cmbCliente.DisplayMember = "NombreCompleto";
                cmbCliente.ValueMember = "PersonaId";
                cmbCliente.SelectedIndex = -1;

                // Modalidad
                var dtModalidad = new DataTable();
                using (var conn = new System.Data.OleDb.OleDbConnection(cs))
                using (var da = new System.Data.OleDb.OleDbDataAdapter("SELECT ModalidadId, Descripcion FROM ModalidadesAlquiler WHERE Activo = True", conn))
                    da.Fill(dtModalidad);

                cmbModalidad.DataSource = dtModalidad;
                cmbModalidad.DisplayMember = "Descripcion";
                cmbModalidad.ValueMember = "ModalidadId";
                if(cmbModalidad.Items.Count > 0) cmbModalidad.SelectedIndex = 0;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbVehiculo.SelectedValue == null || cmbCliente.SelectedValue == null || cmbModalidad.SelectedValue == null)
            {
                MessageBox.Show("Completá todos los campos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var vehiculoId = Convert.ToInt32(cmbVehiculo.SelectedValue);
                var personaId = Convert.ToInt32(cmbCliente.SelectedValue);
                var modalidadId = Convert.ToInt32(cmbModalidad.SelectedValue);
                var now = DateTime.Now;
                var fin = dtpFechaFin.Value;

                if (fin <= now)
                {
                    MessageBox.Show("La fecha de fin debe ser mayor a la actual.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cs = DbConfig.ConnectionString;
                
                // Insertar alquiler en BORRADOR
                OleDbHelper.ExecuteNonQuery(cs,
                    @"INSERT INTO Alquileres (VehiculoId, PersonaId, ModalidadId, FechaInicioPlan, FechaFinPlan, Estado, TotalEstimado, CreadoPorUsuarioId, CreadoEn)
                      VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)",
                    new object[] { vehiculoId, personaId, modalidadId, now, fin, "BORRADOR", 150000m, 1, now });

                // Reservar vehículo
                OleDbHelper.ExecuteNonQuery(cs,
                    "UPDATE Vehiculos SET Estado = 'RESERVADO' WHERE VehiculoId = ?",
                    new object[] { vehiculoId });

                MessageBox.Show("Reserva creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVehiculo = new System.Windows.Forms.Label();
            this.cmbVehiculo = new System.Windows.Forms.ComboBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.lblModalidad = new System.Windows.Forms.Label();
            this.cmbModalidad = new System.Windows.Forms.ComboBox();
            this.lblFechaFin = new System.Windows.Forms.Label();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(142, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Nuevo Alquiler";
            // 
            // lblVehiculo
            // 
            this.lblVehiculo.AutoSize = true;
            this.lblVehiculo.Location = new System.Drawing.Point(22, 70);
            this.lblVehiculo.Name = "lblVehiculo";
            this.lblVehiculo.Size = new System.Drawing.Size(117, 15);
            this.lblVehiculo.TabIndex = 1;
            this.lblVehiculo.Text = "Vehículo Disponible";
            // 
            // cmbVehiculo
            // 
            this.cmbVehiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehiculo.Location = new System.Drawing.Point(25, 90);
            this.cmbVehiculo.Name = "cmbVehiculo";
            this.cmbVehiculo.Size = new System.Drawing.Size(250, 23);
            this.cmbVehiculo.TabIndex = 2;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(22, 130);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(44, 15);
            this.lblCliente.TabIndex = 3;
            this.lblCliente.Text = "Cliente";
            // 
            // cmbCliente
            // 
            this.cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCliente.Location = new System.Drawing.Point(25, 150);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(250, 23);
            this.cmbCliente.TabIndex = 4;
            // 
            // lblModalidad
            // 
            this.lblModalidad.AutoSize = true;
            this.lblModalidad.Location = new System.Drawing.Point(22, 190);
            this.lblModalidad.Name = "lblModalidad";
            this.lblModalidad.Size = new System.Drawing.Size(64, 15);
            this.lblModalidad.TabIndex = 5;
            this.lblModalidad.Text = "Modalidad";
            // 
            // cmbModalidad
            // 
            this.cmbModalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModalidad.Location = new System.Drawing.Point(25, 210);
            this.cmbModalidad.Name = "cmbModalidad";
            this.cmbModalidad.Size = new System.Drawing.Size(250, 23);
            this.cmbModalidad.TabIndex = 6;
            // 
            // lblFechaFin
            // 
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Location = new System.Drawing.Point(22, 250);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Size = new System.Drawing.Size(95, 15);
            this.lblFechaFin.TabIndex = 7;
            this.lblFechaFin.Text = "Fecha Fin (Plan)";
            // 
            // dtpFechaFin
            // 
            this.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFin.Location = new System.Drawing.Point(25, 270);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(250, 23);
            this.dtpFechaFin.TabIndex = 8;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(175, 330);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 35);
            this.btnGuardar.TabIndex = 9;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(65, 330);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 35);
            this.btnCancelar.TabIndex = 10;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FrmAlquilerAM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(304, 391);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.dtpFechaFin);
            this.Controls.Add(this.lblFechaFin);
            this.Controls.Add(this.cmbModalidad);
            this.Controls.Add(this.lblModalidad);
            this.Controls.Add(this.cmbCliente);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.cmbVehiculo);
            this.Controls.Add(this.lblVehiculo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAlquilerAM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Alquiler";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVehiculo;
        private System.Windows.Forms.ComboBox cmbVehiculo;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblModalidad;
        private System.Windows.Forms.ComboBox cmbModalidad;
        private System.Windows.Forms.Label lblFechaFin;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
