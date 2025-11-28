namespace Conjuntos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAsistencia = new System.Windows.Forms.Button();
            this.btnTotalAsistentes = new System.Windows.Forms.Button();
            this.btnNoRegistrados = new System.Windows.Forms.Button();
            this.btnRegistradosNoAsistieron = new System.Windows.Forms.Button();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(30, 30);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(200, 30);
            this.btnRegistrar.Text = "Agregar usuario registrado";
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            // 
            // btnAsistencia
            // 
            this.btnAsistencia.Location = new System.Drawing.Point(30, 70);
            this.btnAsistencia.Size = new System.Drawing.Size(200, 30);
            this.btnAsistencia.Text = "Agregar usuario que asistió";
            this.btnAsistencia.Click += new System.EventHandler(this.btnAsistencia_Click);

            // 
            // btnTotalAsistentes
            // 
            this.btnTotalAsistentes.Location = new System.Drawing.Point(30, 110);
            this.btnTotalAsistentes.Size = new System.Drawing.Size(200, 30);
            this.btnTotalAsistentes.Text = "Total asistentes";
            this.btnTotalAsistentes.Click += new System.EventHandler(this.btnTotalAsistentes_Click);

            // 
            // btnNoRegistrados
            // 
            this.btnNoRegistrados.Location = new System.Drawing.Point(30, 150);
            this.btnNoRegistrados.Size = new System.Drawing.Size(200, 30);
            this.btnNoRegistrados.Text = "Entraron sin registrarse";
            this.btnNoRegistrados.Click += new System.EventHandler(this.btnNoRegistrados_Click);

            // 
            // btnRegistradosNoAsistieron
            // 
            this.btnRegistradosNoAsistieron.Location = new System.Drawing.Point(30, 190);
            this.btnRegistradosNoAsistieron.Size = new System.Drawing.Size(200, 30);
            this.btnRegistradosNoAsistieron.Text = "Registrados que no asistieron";
            this.btnRegistradosNoAsistieron.Click += new System.EventHandler(this.btnRegistradosNoAsistieron_Click);

            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(260, 30);
            this.txtResultado.Multiline = true;
            this.txtResultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResultado.Size = new System.Drawing.Size(300, 300);

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(600, 360);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnAsistencia);
            this.Controls.Add(this.btnTotalAsistentes);
            this.Controls.Add(this.btnNoRegistrados);
            this.Controls.Add(this.btnRegistradosNoAsistieron);
            this.Name = "Form1";
            this.Text = "Gestión de ingreso de usuarios";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAsistencia;
        private System.Windows.Forms.Button btnTotalAsistentes;
        private System.Windows.Forms.Button btnNoRegistrados;
        private System.Windows.Forms.Button btnRegistradosNoAsistieron;
        private System.Windows.Forms.TextBox txtResultado;
    }
}
