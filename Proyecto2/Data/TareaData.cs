using Microsoft.Data.SqlClient;
using Proyecto2.Model.Entities;
using System.Data;

namespace Proyecto2.Data
{
    public class TareaData
    {
        private readonly BdConnection bdConnection;

        public TareaData(BdConnection bdConnection)
        {
            this.bdConnection = bdConnection;
        }
        public bool InsertarTarea(Tarea tarea)
        {
            using (SqlConnection conexion = bdConnection.getConnection())
            using (SqlCommand comando =
                new SqlCommand("dbo.[sp_InsertarTarea]", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@id_proyecto",
                    SqlDbType.Int
                ).Value = tarea.id_proyecto;

                comando.Parameters.Add(
                    "@titulo_tarea",
                    SqlDbType.NVarChar, 50
                ).Value = tarea.titulo_tarea;

                comando.Parameters.Add(
                    "@descripcion_tarea",
                    SqlDbType.NVarChar, -1
                ).Value = tarea.descripcion_tarea;

                comando.Parameters.Add(
                    "@id_asignado",
                    SqlDbType.Int
                ).Value = tarea.id_asignado;

                comando.Parameters.Add(
                    "@id_estado",
                    SqlDbType.TinyInt
                ).Value = tarea.id_estado;

                comando.Parameters.Add(
                    "@id_prioridad",
                    SqlDbType.TinyInt
                ).Value = tarea.id_prioridad;

                comando.Parameters.Add(
                    "@fecha_vencimiento",
                    SqlDbType.DateTime
                ).Value = (object?)tarea.fecha_vencimiento ?? DBNull.Value;

                conexion.Open();

                comando.ExecuteNonQuery();

                return true;
            }
        }

        public List<Tarea> obtenerTareas()
        {
            List<Tarea> tareas = new List<Tarea>();

            using (SqlConnection conexion = bdConnection.getConnection())
            {
                string query = @"
            SELECT *
            FROM dbo.[vw_getTareas]
        ";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.CommandType = CommandType.Text;

                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tarea tarea = new Tarea
                            {
                                id_tarea = Convert.ToInt32(
                                    reader["tarea_id"]),

                                id_proyecto = Convert.ToInt32(
                                    reader["id_proyecto"]),

                                titulo_tarea =
                                    reader["titulo_tarea"].ToString()!,

                                descripcion_tarea =
                                    reader["descripcion_tarea"].ToString()!,

                                id_asignado = Convert.ToInt32(
                                    reader["fk_id_asignado"]),

                                nombre_usuario =
                                    reader["nombre_usuario"].ToString(),

                                fecha_vencimiento =
                                    reader["fecha_vencimiento"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(
                                        reader["fecha_vencimiento"]),

                                fecha_creacion = Convert.ToDateTime(
                                    reader["fecha_creacion"]),

                                id_prioridad = Convert.ToByte(
                                    reader["fk_id_prioridad"]),

                                id_estado = Convert.ToByte(
                                    reader["fk_id_estado"]),

                                nombre_estado =
                                    reader["nombre_estado"].ToString(),

                                nombre_prioridad =
                                    reader["nombre_prioridad"].ToString()
                            };

                            tareas.Add(tarea);
                        }
                    }
                }

                return tareas;
            }

        }
        public bool ActualizarTarea(Tarea tarea)
        {
            using (SqlConnection conexion = bdConnection.getConnection())
            using (SqlCommand comando =
                new SqlCommand("dbo.[sp_ActualizarTarea]", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@id_tarea",
                    SqlDbType.Int
                ).Value = tarea.id_tarea;

                comando.Parameters.Add(
                    "@id_estado",
                    SqlDbType.TinyInt
                ).Value = tarea.id_estado;

                comando.Parameters.Add(
                    "@id_prioridad",
                    SqlDbType.TinyInt
                ).Value = tarea.id_prioridad;

                conexion.Open();

                comando.ExecuteNonQuery();

                return true;
            }
        }
        public bool EliminarTarea(int id_tarea)
        {
            using (SqlConnection conexion = bdConnection.getConnection())
            using (SqlCommand comando =
                new SqlCommand("dbo.[sp_EliminarTarea]", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(
                    "@id_tarea",
                    SqlDbType.Int
                ).Value = id_tarea;

                conexion.Open();

                comando.ExecuteNonQuery();

                return true;
            }
        }
    }
}
