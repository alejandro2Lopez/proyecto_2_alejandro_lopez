using Microsoft.Data.SqlClient;
using Proyecto2.Model.Entities;
using System.Data;
using System.Data.Common;

namespace Proyecto2.Data
{
    public class UsuarioData
    {
        private readonly BdConnection bdConnection;
      
        public UsuarioData(BdConnection bdConnection)
        {
            this.bdConnection = bdConnection;
        }

        public UsuarioData () { 
        
        }
    
        public Usuario? ValidarUsuario(string email, string password)
        {
            using (SqlConnection conexion = bdConnection.getConnection())
            using (SqlCommand comando =
                new SqlCommand("dbo.[sp_ValidarUsuario]", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@email_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = email;

                comando.Parameters.Add(
                    "@contrasenia_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = password;

                conexion.Open();

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Usuario
                        {
                            id_usuario = Convert.ToInt32(
                                reader["id_usuario"]),

                            nombre_usuario =
                                reader["nombre_usuario"].ToString()!,

                            email_usuario =
                                reader["email_usuario"].ToString()!,

                            rol = new Rol
                            {
                                Id_rol = Convert.ToByte(
                                    reader["fk_id_rol"]),
                                nombre_rol = reader["nombre_rol"].ToString()!
                            },

                            activo = Convert.ToBoolean(
                                reader["activo"])
                        };
                    }
                }
            }

            return null;
        }
        public bool InsertarUsuario(Usuario usuario)
        {
            using (SqlConnection conexion = bdConnection.getConnection())
            using (SqlCommand comando =
                new SqlCommand("dbo.[sp_InsertarUsuario]", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@nombre_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = usuario.nombre_usuario;

                comando.Parameters.Add(
                    "@email_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = usuario.email_usuario;

                comando.Parameters.Add(
                    "@contrasenia_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = usuario.contrasennia;

                comando.Parameters.Add(
                    "@fk_id_rol",
                    SqlDbType.TinyInt
                ).Value = usuario.rol.Id_rol;

                conexion.Open();

                comando.ExecuteNonQuery();

                return true;
            }
        }
        public List<Usuario> obtenerUsuarios()
        {
            List<Usuario> usuarios = new List<Usuario>();

            using (SqlConnection conexion = bdConnection.getConnection())
            {
                string query = @"
            SELECT *
            FROM dbo.[vw_getUsuarios]
        ";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.CommandType = CommandType.Text;

                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Usuario usuario = new Usuario
                            {
                                id_usuario = Convert.ToInt32(
                                    reader["id_usuario"]),

                                nombre_usuario =
                                    reader["nombre_usuario"].ToString()!,

                                email_usuario =
                                    reader["email_usuario"].ToString()!,

                                fecha_registro = Convert.ToDateTime(
                                    reader["fecha_registro"]),

                                activo = Convert.ToBoolean(
                                    reader["activo"]),

                                rol = new Rol
                                {
                                    Id_rol = Convert.ToByte(
                                        reader["id_rol"]),

                                    nombre_rol =
                                        reader["nombre_rol"].ToString()!
                                }
                            };

                            usuarios.Add(usuario);
                        }
                    }
                }

                return usuarios;
            }
        }
        public bool ActualizarUsuario(Usuario usuario)
        {
            using (SqlConnection conexion = bdConnection.getConnection())
            using (SqlCommand comando =
                new SqlCommand("dbo.[sp_ActualizarUsuario]", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@id_usuario",
                    SqlDbType.Int
                ).Value = usuario.id_usuario;

                comando.Parameters.Add(
                    "@nombre_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = usuario.nombre_usuario;

                comando.Parameters.Add(
                    "@email_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = usuario.email_usuario;

                comando.Parameters.Add(
                    "@contrasenia_usuario",
                    SqlDbType.NVarChar, 100
                ).Value = (object?)usuario.contrasennia ?? DBNull.Value;

                comando.Parameters.Add(
                    "@fk_id_rol",
                    SqlDbType.TinyInt
                ).Value = usuario.rol.Id_rol;

                comando.Parameters.Add(
                    "@activo",
                    SqlDbType.Bit
                ).Value = usuario.activo;

                conexion.Open();

                comando.ExecuteNonQuery();

                return true;
            }
        }
        public bool EliminarUsuario(int id_usuario)
        {
            using (SqlConnection conexion = bdConnection.getConnection())
            using (SqlCommand comando =
                new SqlCommand("dbo.[sp_EliminarUsuario]", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@id_usuario",
                    SqlDbType.Int
                ).Value = id_usuario;

                conexion.Open();

                comando.ExecuteNonQuery();

                return true;
            }
        }
    }
    }
