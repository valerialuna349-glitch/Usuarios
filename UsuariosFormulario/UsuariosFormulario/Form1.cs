using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidades;
using Logica;


namespace UsuariosFormulario
{
    public partial class FrmLogin : Form
    {
        private UsuarioManejador _usuarioManejador;
        public FrmLogin()
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            string usuario = TxtUsuario.Text;
            string clave = TxtClave.Text;

            var resultado = _usuarioManejador.ValidarLogin(usuario, clave);

            if (resultado.EsValido)
            {
                FrmVerUsuarios menuPrincipal = new FrmVerUsuarios(resultado.UsuarioEncontrado);
                menuPrincipal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error Login", MessageBoxButtons.OK);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
