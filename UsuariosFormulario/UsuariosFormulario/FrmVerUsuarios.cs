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
    public partial class FrmVerUsuarios : Form
    {
        public UsuarioManejador _usuarioManejador;
        private Usuarios _usuario;
        public FrmVerUsuarios(Usuarios usuario)
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
            _usuario = usuario;
            LblUsuario.Text = usuario.NombreUsuario;
        }


        private void FrmVerUsuarios_Load(object sender, EventArgs e)
        {
            
            if (!_usuarioManejador.PuedeLeerUsuarios())
            {
                MessageBox.Show("No tienes permiso para ver este módulo.");
                Close();
                
            }

            CargarUsuarios();
        }



        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void DtgDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var columna = DtgDatos.Columns[e.ColumnIndex];
            if (columna is DataGridViewButtonColumn btn && btn.Name == "Borrar")
            {
                int idUsuario = Convert.ToInt32(DtgDatos.Rows[e.RowIndex].Cells["Id_Usuario"].Value);
                string mensaje = _usuarioManejador.BorrarUsuario(idUsuario);
                MessageBox.Show(mensaje, "Resultado", MessageBoxButtons.OK);

                CargarUsuarios();

            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            FrmAgregarUsuario au = new FrmAgregarUsuario(_usuario);
            au.Show();
            
            CargarUsuarios();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CargarUsuarios()
        {

            var resultado = _usuarioManejador.PrepararUsuariosConPermisosGrid();

            DtgDatos.DataSource = resultado.Usuarios;
            DtgDatos.Columns["Id_Usuario"].Visible = false;

           
            for (int i = DtgDatos.Columns.Count - 1; i >= 0; i--)
            {
                if (DtgDatos.Columns[i] is DataGridViewButtonColumn)
                    DtgDatos.Columns.RemoveAt(i);
            }

            foreach (var boton in resultado.Botones)
            {
                DtgDatos.Columns.Add(boton);
            }

            DtgDatos.AutoResizeColumns();
            DtgDatos.AutoResizeRows();

        }
    }
}
