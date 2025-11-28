namespace Conjuntos
{
    partial class CapturaForm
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
            this.lblMensaje = new System.Windows.Forms.Label();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.SuspendLayout();

             
            this.lblMensaje.Location = new System.Drawing.Point(20, 20);
            this.lblMensaje.Size = new System.Drawing.Size(250, 20);

             
            this.txtValor.Location = new System.Drawing.Point(20, 50);
            this.txtValor.Size = new System.Drawing.Size(250, 20);

            
            this.btnAceptar.Location = new System.Drawing.Point(90, 80);
            this.btnAceptar.Size = new System.Drawing.Size(100, 30);
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
 
            this.ClientSize = new System.Drawing.Size(300, 130);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.btnAceptar);
            this.Text = "Captura de datos";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Button btnAceptar;
    }
}
