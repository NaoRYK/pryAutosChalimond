using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using pryAutosChalimond.Data;

namespace pryAutosChalimond.Ui.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            Theme.ApplyTo(this); // Aplicar fuente y color de fondo
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                var cs = DbConfig.ConnectionString;

                // Vehículos activos
                int totalVehiculos = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT COUNT(*) FROM Vehiculos WHERE Activo = True"));
                lblTotalVehiculos.Text = totalVehiculos.ToString();

                // Vehículos alquilados
                int alquilados = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT COUNT(*) FROM Vehiculos WHERE Estado = 'ALQUILADO'"));
                lblAlquilados.Text = alquilados.ToString();

                // Alquileres activos
                int alquileresActivos = Convert.ToInt32(OleDbHelper.ExecuteScalar(cs, "SELECT COUNT(*) FROM Alquileres WHERE Estado = 'ACTIVO'"));
                lblAlquileresActivos.Text = alquileresActivos.ToString();

                // Recaudación del mes actual (Pagos confirmados)
                var primerDiaMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var objRecaudacion = OleDbHelper.ExecuteScalar(cs, 
                    "SELECT SUM(Importe) FROM Pagos WHERE Estado = 'CONFIRMADO' AND FechaPago >= ?",
                    new object[] { primerDiaMes });
                
                decimal recaudacion = objRecaudacion == DBNull.Value ? 0 : Convert.ToDecimal(objRecaudacion);
                lblRecaudacion.Text = $"$ {recaudacion:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotalVehiculosTitle = new System.Windows.Forms.Label();
            this.lblTotalVehiculos = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblAlquilados = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblAlquileresActivos = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblRecaudacion = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(211, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Resumen del Estado";
            
            // panel1 (Total Vehículos)
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblTotalVehiculos);
            this.panel1.Controls.Add(this.lblTotalVehiculosTitle);
            this.panel1.Location = new System.Drawing.Point(25, 70);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 1;
            
            this.lblTotalVehiculosTitle.AutoSize = true;
            this.lblTotalVehiculosTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalVehiculosTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTotalVehiculosTitle.Name = "lblTotalVehiculosTitle";
            this.lblTotalVehiculosTitle.Size = new System.Drawing.Size(89, 15);
            this.lblTotalVehiculosTitle.Text = "Total Vehículos";
            
            this.lblTotalVehiculos.AutoSize = true;
            this.lblTotalVehiculos.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalVehiculos.ForeColor = System.Drawing.Color.FromArgb(22, 101, 216);
            this.lblTotalVehiculos.Location = new System.Drawing.Point(15, 40);
            this.lblTotalVehiculos.Name = "lblTotalVehiculos";
            this.lblTotalVehiculos.Size = new System.Drawing.Size(38, 45);
            this.lblTotalVehiculos.Text = "0";

            // panel2 (Vehículos Alquilados)
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblAlquilados);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(245, 70);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 100);
            this.panel2.TabIndex = 2;

            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(15, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 15);
            this.label2.Text = "Vehículos Alquilados";

            this.lblAlquilados.AutoSize = true;
            this.lblAlquilados.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblAlquilados.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblAlquilados.Location = new System.Drawing.Point(15, 40);
            this.lblAlquilados.Name = "lblAlquilados";
            this.lblAlquilados.Size = new System.Drawing.Size(38, 45);
            this.lblAlquilados.Text = "0";

            // panel3 (Alquileres Activos)
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lblAlquileresActivos);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Location = new System.Drawing.Point(465, 70);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 100);
            this.panel3.TabIndex = 3;

            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(15, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 15);
            this.label4.Text = "Alquileres Activos";

            this.lblAlquileresActivos.AutoSize = true;
            this.lblAlquileresActivos.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblAlquileresActivos.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblAlquileresActivos.Location = new System.Drawing.Point(15, 40);
            this.lblAlquileresActivos.Name = "lblAlquileresActivos";
            this.lblAlquileresActivos.Size = new System.Drawing.Size(38, 45);
            this.lblAlquileresActivos.Text = "0";

            // panel4 (Recaudación)
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.lblRecaudacion);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Location = new System.Drawing.Point(25, 190);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(420, 100);
            this.panel4.TabIndex = 4;

            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(15, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 15);
            this.label6.Text = "Recaudación del Mes (Pagos)";

            this.lblRecaudacion.AutoSize = true;
            this.lblRecaudacion.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblRecaudacion.ForeColor = System.Drawing.Color.FromArgb(22, 101, 216);
            this.lblRecaudacion.Location = new System.Drawing.Point(15, 40);
            this.lblRecaudacion.Name = "lblRecaudacion";
            this.lblRecaudacion.Size = new System.Drawing.Size(117, 45);
            this.lblRecaudacion.Text = "$ 0.00";

            // DashboardView
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTitle);
            this.Name = "DashboardView";
            this.Size = new System.Drawing.Size(800, 500);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTotalVehiculos;
        private System.Windows.Forms.Label lblTotalVehiculosTitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblAlquilados;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblAlquileresActivos;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblRecaudacion;
        private System.Windows.Forms.Label label6;
    }
}
