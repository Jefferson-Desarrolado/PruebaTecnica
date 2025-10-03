using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.ModeloDAO
{
    public class ProductoCategoriaDAO
    {
        public List<ProductoCategoria> Listar()
        {
            List<ProductoCategoria> lista = new List<ProductoCategoria>();

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT pc.prc_id, pc.pro_id, pc.cat_id, 
                                pc.prc_activo, pc.prc_fecha_asignacion,
                                p.pro_nombre, c.cat_nombre
                                FROM tbl_producto_categoria pc
                                INNER JOIN tbl_producto p ON pc.pro_id = p.pro_id
                                INNER JOIN tbl_categoria c ON pc.cat_id = c.cat_id
                                ORDER BY pc.prc_fecha_asignacion DESC";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProductoCategoria pc = new ProductoCategoria
                        {
                            PrcId = reader.GetInt32("prc_id"),
                            ProId = reader.GetInt32("pro_id"),
                            CatId = reader.GetInt32("cat_id"),
                            PrcActivo = reader.GetBoolean("prc_activo"),
                            PrcFechaAsignacion = reader.GetDateTime("prc_fecha_asignacion"),
                            ProNombre = reader.GetString("pro_nombre"),
                            CatNombre = reader.GetString("cat_nombre")
                        };
                        lista.Add(pc);
                    }
                }
            }

            return lista;
        }

        public ProductoCategoria ObtenerPorId(int id)
        {
            ProductoCategoria pc = null;

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT pc.prc_id, pc.pro_id, pc.cat_id, 
                                pc.prc_activo, pc.prc_fecha_asignacion,
                                p.pro_nombre, c.cat_nombre
                                FROM tbl_producto_categoria pc
                                INNER JOIN tbl_producto p ON pc.pro_id = p.pro_id
                                INNER JOIN tbl_categoria c ON pc.cat_id = c.cat_id
                                WHERE pc.prc_id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        pc = new ProductoCategoria
                        {
                            PrcId = reader.GetInt32("prc_id"),
                            ProId = reader.GetInt32("pro_id"),
                            CatId = reader.GetInt32("cat_id"),
                            PrcActivo = reader.GetBoolean("prc_activo"),
                            PrcFechaAsignacion = reader.GetDateTime("prc_fecha_asignacion"),
                            ProNombre = reader.GetString("pro_nombre"),
                            CatNombre = reader.GetString("cat_nombre")
                        };
                    }
                }
            }

            return pc;
        }

        public bool Insertar(ProductoCategoria productoCategoria)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = @"INSERT INTO tbl_producto_categoria 
                                    (pro_id, cat_id, prc_activo) 
                                    VALUES (@proId, @catId, @activo)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@proId", productoCategoria.ProId);
                    cmd.Parameters.AddWithValue("@catId", productoCategoria.CatId);
                    cmd.Parameters.AddWithValue("@activo", productoCategoria.PrcActivo);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al insertar relación: " + ex.Message);
                }
            }
        }

        public bool Actualizar(ProductoCategoria productoCategoria)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = @"UPDATE tbl_producto_categoria 
                                    SET pro_id = @proId, 
                                        cat_id = @catId, 
                                        prc_activo = @activo 
                                    WHERE prc_id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", productoCategoria.PrcId);
                    cmd.Parameters.AddWithValue("@proId", productoCategoria.ProId);
                    cmd.Parameters.AddWithValue("@catId", productoCategoria.CatId);
                    cmd.Parameters.AddWithValue("@activo", productoCategoria.PrcActivo);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al actualizar relación: " + ex.Message);
                }
            }
        }

        public bool Eliminar(int id)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = "DELETE FROM tbl_producto_categoria WHERE prc_id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al eliminar relación: " + ex.Message);
                }
            }
        }

        public bool EliminarPorProductoYCategoria(int productoId, int categoriaId)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = @"DELETE FROM tbl_producto_categoria 
                                    WHERE pro_id = @proId AND cat_id = @catId";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@proId", productoId);
                    cmd.Parameters.AddWithValue("@catId", categoriaId);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al eliminar relación: " + ex.Message);
                }
            }
        }

        public bool ExisteRelacion(int productoId, int categoriaId)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT COUNT(*) 
                                FROM tbl_producto_categoria 
                                WHERE pro_id = @proId AND cat_id = @catId";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@proId", productoId);
                cmd.Parameters.AddWithValue("@catId", categoriaId);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}