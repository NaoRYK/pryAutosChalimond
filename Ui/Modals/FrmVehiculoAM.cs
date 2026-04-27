using System;
using System.Drawing;
using System.Windows.Forms;
using pryAutosChalimond.Data;
using pryAutosChalimond.Ui;

namespace pryAutosChalimond.Ui.Modals
{
    public partial class FrmVehiculoAM : Form
    {
        public FrmVehiculoAM()
        {
            InitializeComponent();
            Theme.ApplyTo(this);
            Theme.StylePrimaryButton(btnGuardar);
            Theme.StyleSecondaryButton(btnCancelar);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones simples
            if (string.IsNullOrWhiteSpace(txtPatente.Text) || 
                string.IsNullOrWhiteSpace(txtAnio.Text))
            {
                MessageBox.Show("Completá los campos obligatorios.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anio))
            {
                MessageBox.Show("El año debe ser un número válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var cs = DbConfig.ConnectionString;
                
                // Asegurar catálogo de marcas y modelos
                EnsureBaseCatalogs(cs);
                int modeloId = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT TOP 1 ModeloId FROM Modelos ORDER BY ModeloId"));

                OleDbHelper.ExecuteNonQuery(cs,
                    @"INSERT INTO Vehiculos (ModeloId, Patente, Anio, Color, Kilometraje, Estado, Activo, CreadoEn)
                      VALUES (?, ?, ?, ?, ?, ?, ?, ?)",
                    new object[] { 
                        modeloId, 
                        txtPatente.Text.Trim().ToUpperInvariant(), 
                        anio, 
                        txtColor.Text.Trim(), 
                        0, // Kilometraje inicial
                        "DISPONIBLE", 
                        true, 
                        DateTime.Now 
                    });

                MessageBox.Show("Vehículo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureBaseCatalogs(string cs)
        {
            var marcaCount = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT COUNT(*) FROM Marcas"));
            if (marcaCount == 0)
                OleDbHelper.ExecuteNonQuery(cs, "INSERT INTO Marcas (Nombre, Activo) VALUES (?, ?)", new object[] { "Generica", true });

            var modeloCount = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT COUNT(*) FROM Modelos"));
            if (modeloCount == 0)
            {
                var marcaId = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT TOP 1 MarcaId FROM Marcas ORDER BY MarcaId"));
                OleDbHelper.ExecuteNonQuery(cs, "INSERT INTO Modelos (MarcaId, Nombre, Activo) VALUES (?, ?, ?)", new object[] { marcaId, "Base", true });
            }
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPatente = new System.Windows.Forms.Label();
            this.txtPatente = new System.Windows.Forms.TextBox();
            this.lblAnio = new System.Windows.Forms.Label();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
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
            this.lblTitle.Size = new System.Drawing.Size(150, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Nuevo Vehículo";
            // 
            // lblPatente
            // 
            this.lblPatente.AutoSize = true;
            this.lblPatente.Location = new System.Drawing.Point(22, 70);
            this.lblPatente.Name = "lblPatente";
            this.lblPatente.Size = new System.Drawing.Size(47, 15);
            this.lblPatente.TabIndex = 1;
            this.lblPatente.Text = "Patente";
            // 
            // txtPatente
            // 
            this.txtPatente.Location = new System.Drawing.Point(25, 90);
            this.txtPatente.Name = "txtPatente";
            this.txtPatente.Size = new System.Drawing.Size(250, 23);
            this.txtPatente.TabIndex = 2;
            // 
            // lblAnio
            // 
            this.lblAnio.AutoSize = true;
            this.lblAnio.Location = new System.Drawing.Point(22, 130);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Size = new System.Drawing.Size(29, 15);
            this.lblAnio.TabIndex = 3;
            this.lblAnio.Text = "Año";
            // 
            // txtAnio
            // 
            this.txtAnio.Location = new System.Drawing.Point(25, 150);
            this.txtAnio.Name = "txtAnio";
            this.txtAnio.Size = new System.Drawing.Size(250, 23);
            this.txtAnio.TabIndex = 4;
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(22, 190);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(36, 15);
            this.lblColor.TabIndex = 5;
            this.lblColor.Text = "Color";
            // 
            // txtColor
            // 
            this.txtColor.Location = new System.Drawing.Point(25, 210);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(250, 23);
            this.txtColor.TabIndex = 6;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(175, 260);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 35);
            this.btnGuardar.TabIndex = 7;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(65, 260);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 35);
            this.btnCancelar.TabIndex = 8;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FrmVehiculoAM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(304, 321);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.txtAnio);
            this.Controls.Add(this.lblAnio);
            this.Controls.Add(this.txtPatente);
            this.Controls.Add(this.lblPatente);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmVehiculoAM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Vehículo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPatente;
        private System.Windows.Forms.TextBox txtPatente;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
