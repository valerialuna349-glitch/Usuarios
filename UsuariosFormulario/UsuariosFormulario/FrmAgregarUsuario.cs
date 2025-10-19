using Entidades;
using Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UsuariosFormulario
{
    public partial class FrmAgregarUsuario : Form
    {
        private Usuarios _usuario;
        private UsuarioManejador _usuarioManejador;
        public FrmAgregarUsuario(Usuarios usuario)
        {
            InitializeComponent();
            _usuario = usuario;
            LblUsuario.Text = usuario.NombreUsuario;
            _usuarioManejador = new UsuarioManejador();
            if (!_usuarioManejador.PuedeEscribirUsuarios())
            {
                MessageBox.Show("No tienes permiso para agregar usuarios.", "Acceso Denegado");
                
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            List<Permisos> permisos = new List<Permisos>
{
    new Permisos
    {
        NombreModulo = "usuarios",
        PermisoEscritura = CbEscritura.Checked,
        PermisoLeerAbrir = CbLectura.Checked
    }
};

            string mensaje = _usuarioManejador.AgregarUsuarioConPermisos(
                TxtNombre.Text.Trim(),
                TxtClave.Text.Trim(),
                TxtCorreo.Text.Trim(),
                permisos
            );

            MessageBox.Show(mensaje);
            this.Close();



        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
