using Conjuntos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Conjuntos
{
    public partial class Form1 : Form
    {
        HashSet<string> usuariosRegistrados = new HashSet<string>();
        HashSet<string> usuariosEnEvento = new HashSet<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            using (CapturaForm frm = new CapturaForm("Ingrese usuario registrado"))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    usuariosRegistrados.Add(frm.ValorCapturado);
                    MessageBox.Show("Usuario registrado correctamente");
                }
            }
        }

        private void btnAsistencia_Click(object sender, EventArgs e)
        {
            using (CapturaForm frm = new CapturaForm("Ingrese usuario que asistió"))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    usuariosEnEvento.Add(frm.ValorCapturado);
                    MessageBox.Show("Registro de asistencia guardado");
                }
            }
        }

        private void btnTotalAsistentes_Click(object sender, EventArgs e)
        {
            txtResultado.Text = $"Total de asistentes: {usuariosEnEvento.Count}";
        }

        private void btnNoRegistrados_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "Personas que asistieron sin estar registradas:\r\n";

            var noRegistrados = usuariosEnEvento.Except(usuariosRegistrados);

            foreach (var u in noRegistrados)
                txtResultado.Text += u + "\r\n";
        }

        private void btnRegistradosNoAsistieron_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "Personas registradas que NO asistieron:\r\n";

            var noAsistieron = usuariosRegistrados.Except(usuariosEnEvento);

            foreach (var u in noAsistieron)
                txtResultado.Text += u + "\r\n";
        }
    }
}
