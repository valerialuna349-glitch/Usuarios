using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace AccesoDatos
{
    public class AccesoUsuario
    {
        private Conexion _conexion;
        private const string ConnectionStrigName = "MySQLConexion";

        public AccesoUsuario()
        {
            _conexion = new Conexion(ConnectionStrigName);
        }

        public DataSet ValidarCredenciales(string nombreusuario, string clave)
        {
            string query = $"SELECT\r\n    u.Id AS ID_Usuario,\r\n    u.NombreUsuario,\r\n    u.Email,\r\n    m.nombre AS Nombre_Modulo,\r\n    up.permiso_escritura AS Permiso_Escritura,\r\n    up.permiso_leer_abrir AS Permiso_Leer_Abrir\r\nFROM\r\n    usuarios u\r\nJOIN\r\n    usuarios_permisos up ON u.Id = up.usuario_id\r\nJOIN\r\n    modulos m ON up.modulo_id = m.id\r\nWHERE\r\n    u.NombreUsuario = '{nombreusuario}' AND u.Clave = '{clave}'\r\nORDER BY\r\n    u.NombreUsuario, m.nombre;";

            return _conexion.Consultar(query, "usuarios");
        }

        public DataTable ObtenerUsuarios()
        {
            string consulta = "SELECT Id AS Id_Usuario, NombreUsuario, Email FROM usuarios";
            DataSet ds = _conexion.Consultar(consulta, "usuarios"); 
            return ds.Tables["usuarios"];
        }

        public string BorrarUsuario(int idUsuario)
        {
            _conexion.Comando($"DELETE FROM usuarios_permisos WHERE usuario_id = {idUsuario}");
            return _conexion.Comando($"DELETE FROM usuarios WHERE Id = {idUsuario}");
        }

        public string AgregarUsuario(string nombreUsuario, string clave, string email)
        {
            string consulta = $"INSERT INTO usuarios (NombreUsuario, Clave, Email) VALUES ('{nombreUsuario}', '{clave}', '{email}')";
            return _conexion.Comando(consulta);
        }

        public List<Permisos> ObtenerPermisos(int usuarioId)
{
    List<Permisos> lista = new List<Permisos>();
    string q = $"SELECT m.nombre AS NombreModulo, up.permiso_escritura, up.permiso_leer_abrir " +
               $"FROM usuarios_permisos up JOIN modulos m ON up.modulo_id = m.id " +
               $"WHERE up.usuario_id = {usuarioId}";
    DataSet ds = _conexion.Consultar(q, "permisos");
    foreach (DataRow row in ds.Tables[0].Rows)
    {
        lista.Add(new Permisos
        {
            NombreModulo = row["NombreModulo"].ToString(),
            PermisoEscritura = Convert.ToBoolean(row["permiso_escritura"]),
            PermisoLeerAbrir = Convert.ToBoolean(row["permiso_leer_abrir"])
        });
    }
    return lista;
}



        public int AgregarUsuarioConPermisos(string nombreUsuario, string clave, string email, List<Permisos> permisos)
        {
            int nuevoId = 0;

            try
            {
               
                string consultaUsuario = $"INSERT INTO usuarios (NombreUsuario, Clave, Email) VALUES ('{nombreUsuario}', '{clave}', '{email}');";
                string resultado = _conexion.Comando(consultaUsuario);
                if (!resultado.StartsWith("Correcto"))
                    throw new Exception(resultado);

                
                string consultaUltimoId = "SELECT LAST_INSERT_ID();";
                DataSet ds = _conexion.Consultar(consultaUltimoId, "ultimoId");
                nuevoId = Convert.ToInt32(ds.Tables[0].Rows[0][0]);

                
                string consultaUltimoPermiso = "SELECT IFNULL(MAX(id), 0) FROM usuarios_permisos;";
                DataSet dsPermiso = _conexion.Consultar(consultaUltimoPermiso, "ultimoPermiso");
                int ultimoIdPermiso = Convert.ToInt32(dsPermiso.Tables[0].Rows[0][0]);

               
                foreach (var permiso in permisos)
                {
                    
                    string consultaModulo = $"SELECT id FROM modulos WHERE nombre = '{permiso.NombreModulo}'";
                    DataSet dsModulo = _conexion.Consultar(consultaModulo, "modulo");
                    if (dsModulo.Tables[0].Rows.Count == 0)
                        throw new Exception($"No se encontró el módulo '{permiso.NombreModulo}' en la base de datos.");

                    int moduloId = Convert.ToInt32(dsModulo.Tables[0].Rows[0][0]);
                    ultimoIdPermiso++;

                    string consultaPermiso = $"INSERT INTO usuarios_permisos (id, usuario_id, modulo_id, permiso_escritura, permiso_leer_abrir) " +
                                             $"VALUES ({ultimoIdPermiso}, {nuevoId}, {moduloId}, {(permiso.PermisoEscritura ? 1 : 0)}, {(permiso.PermisoLeerAbrir ? 1 : 0)});";

                    string resPermiso = _conexion.Comando(consultaPermiso);
                    if (!resPermiso.StartsWith("Correcto"))
                        throw new Exception(resPermiso);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar usuario con permisos: " + ex.Message);
            }

            return nuevoId;
        }



    }
}
