using AccesoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;
using System.Drawing;
using System.Windows.Forms;

namespace Logica
{
    public class UsuarioManejador
    {
        public static Usuarios _usuarioActual { get; private set; }
        public AccesoUsuario _usuarioAccesoDatos;
      
        public UsuarioManejador()
        {
            _usuarioAccesoDatos = new AccesoUsuario();
        }

        public (bool EsValido, string Mensaje, Usuarios UsuarioEncontrado) ValidarLogin(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            {
                return (false, "Por favor, ingrese el nombre de usuario y la clave", null);
            }

            DataSet ds = _usuarioAccesoDatos.ValidarCredenciales(usuario, clave);
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count >= 1)
            {
                DataTable dt = ds.Tables[0];
                Usuarios user = new Usuarios();

                foreach (DataRow row in dt.Rows)
                {
                    if (user.Id == 0)
                    {
                        user.Id = Convert.ToInt32(row["Id_Usuario"]);
                        user.NombreUsuario = row["NombreUsuario"].ToString();
                        user.Email = row["Email"].ToString();
                    }

                    Permisos permisos = new Permisos
                    {
                        NombreModulo = row["Nombre_Modulo"].ToString(),
                        PermisoEscritura = Convert.ToBoolean(row["Permiso_Escritura"]),
                        PermisoLeerAbrir = Convert.ToBoolean(row["Permiso_Leer_Abrir"])
                    };

                    user.Permisos.Add(permisos);

                }

                _usuarioActual = user;

                return (true, "Inicio de sesion exitoso", user);
            }

            else
            {
                return (false, "Credenciales Incorrectas. Verificar usuario y Clave", null);
            }

            return (false, "Error Inesperado", null);
     
        }


        public DataTable ObtenerUsuarios()
        {
            return _usuarioAccesoDatos.ObtenerUsuarios();
        }

        public bool PuedeEscribirUsuarios()
        {
            if (_usuarioActual == null) return false;

            foreach (var permiso in _usuarioActual.Permisos)
            {
                if (permiso.NombreModulo == "usuarios" && permiso.PermisoEscritura)
                    return true;
            }

            return false;
        }

        public bool PuedeLeerUsuarios()
        {
            if (_usuarioActual == null) return false;

            foreach (var permiso in _usuarioActual.Permisos)
            {
                if (permiso.NombreModulo == "usuarios" && permiso.PermisoLeerAbrir)
                    return true;
            }

            return false;
        }

        
        public (DataTable Usuarios, List<(string Titulo, Color Color)> Botones) ObtenerUsuariosParaGrid()
        {
            DataTable dt = _usuarioAccesoDatos.ObtenerUsuarios();
            List<(string, Color)> botones = new List<(string, Color)>();

            if (PuedeEscribirUsuarios())
            {
                botones.Add(("Modificar", Color.Orange));
                botones.Add(("Borrar", Color.Gray));
            }

            return (dt, botones);
        }

        public DataGridViewButtonColumn CrearBoton(string titulo, Color color)
        {
            return new DataGridViewButtonColumn
            {
                Name = titulo, 
                Text = titulo,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Popup,
                DefaultCellStyle = { BackColor = color, ForeColor = Color.White }
            };
        }

        public string BorrarUsuario(int idUsuario)
        {
            
            if (_usuarioActual == null)
                return "No hay usuario en sesión.";

            if (!PuedeEscribirUsuarios())
                return "No tienes permiso para eliminar usuarios.";

            string resultado = _usuarioAccesoDatos.BorrarUsuario(idUsuario);
            return resultado;
        }

        public (DataTable Usuarios, List<DataGridViewButtonColumn> Botones) PrepararUsuariosGrid()
        {
            DataTable dt = ObtenerUsuarios();
            List<DataGridViewButtonColumn> botones = new List<DataGridViewButtonColumn>();

            if (PuedeEscribirUsuarios())
            {
                botones.Add(CrearBoton("Modificar", Color.Orange));
                botones.Add(CrearBoton("Borrar", Color.Gray));
            }

            return (dt, botones);
        }

        public string AgregarUsuario(string nombreUsuario, string clave, string email)
        {
            if (_usuarioActual == null)
                return "No hay usuario en sesión.";

            if (!PuedeEscribirUsuarios())
                return "No tienes permiso para agregar usuarios.";

            return _usuarioAccesoDatos.AgregarUsuario(nombreUsuario, clave, email);
        }


        public (DataTable Usuarios, List<DataGridViewButtonColumn> Botones) PrepararUsuariosConPermisosGrid()
        {
            // Obtener la tabla de usuarios
            DataTable dt = _usuarioAccesoDatos.ObtenerUsuarios();

            // Agregar columnas temporales para permisos
            if (!dt.Columns.Contains("Permiso_Usuarios_Escritura"))
                dt.Columns.Add("Permiso_Usuarios_Escritura", typeof(string));
            if (!dt.Columns.Contains("Permiso_Usuarios_Lectura"))
                dt.Columns.Add("Permiso_Usuarios_Lectura", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                int usuarioId = Convert.ToInt32(row["Id_Usuario"]);
                // Buscar los permisos de este usuario
                var permisos = _usuarioAccesoDatos.ObtenerPermisos(usuarioId); 
                var permisoUsuarios = permisos.FirstOrDefault(p => p.NombreModulo == "usuarios");
                if (permisoUsuarios != null)
                {
                    row["Permiso_Usuarios_Escritura"] = permisoUsuarios.PermisoEscritura ? "Sí" : "No";
                    row["Permiso_Usuarios_Lectura"] = permisoUsuarios.PermisoLeerAbrir ? "Sí" : "No";
                }
                else
                {
                    row["Permiso_Usuarios_Escritura"] = "No";
                    row["Permiso_Usuarios_Lectura"] = "No";
                }
            }

            // Crear botones según permisos
            List<DataGridViewButtonColumn> botones = new List<DataGridViewButtonColumn>();
            if (PuedeEscribirUsuarios())
            {
                botones.Add(CrearBoton("Borrar", Color.Gray));
            }

            return (dt, botones);
        }

        public string AgregarUsuarioConPermisos(string nombre, string clave, string email, List<Permisos> permisos)
        {
            if (_usuarioActual == null)
                return "No hay usuario en sesión.";

            if (!PuedeEscribirUsuarios())
                return "No tienes permiso para agregar usuarios.";

            try
            {
                int nuevoId = _usuarioAccesoDatos.AgregarUsuarioConPermisos(nombre, clave, email, permisos);

                return $"Usuario agregado con ID {nuevoId}";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }


    }
}
