using System;
using System.Windows.Forms;

namespace Conjuntos
{
    public partial class CapturaForm : Form
    {
        public string ValorCapturado = "";

        public CapturaForm(string mensaje)
        {
            InitializeComponent();
            lblMensaje.Text = mensaje;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            ValorCapturado = txtValor.Text.Trim();
            DialogResult = DialogResult.OK;
        }
    }
}
