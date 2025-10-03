using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.ModeloDAO
{
    public class ProductoDAO
    {
        public List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT pro_id, pro_nombre, pro_descripcion, pro_precio, 
                                pro_stock, pro_activo, pro_fecha_creacion 
                                FROM tbl_producto 
                                ORDER BY pro_fecha_creacion DESC";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Producto producto = new Producto
                        {
                            ProId = reader.GetInt32("pro_id"),
                            ProNombre = reader.GetString("pro_nombre"),
                            ProDescripcion = reader.GetString("pro_descripcion"),
                            ProPrecio = reader.GetDecimal("pro_precio"),
                            ProStock = reader.GetInt32("pro_stock"),
                            ProActivo = reader.GetBoolean("pro_activo"),
                            ProFechaCreacion = reader.GetDateTime("pro_fecha_creacion")
                        };
                        lista.Add(producto);
                    }
                }
            }

            return lista;
        }

        public Producto ObtenerPorId(int id)
        {
            Producto producto = null;

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT pro_id, pro_nombre, pro_descripcion, pro_precio, 
                                pro_stock, pro_activo, pro_fecha_creacion 
                                FROM tbl_producto 
                                WHERE pro_id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        producto = new Producto
                        {
                            ProId = reader.GetInt32("pro_id"),
                            ProNombre = reader.GetString("pro_nombre"),
                            ProDescripcion = reader.GetString("pro_descripcion"),
                            ProPrecio = reader.GetDecimal("pro_precio"),
                            ProStock = reader.GetInt32("pro_stock"),
                            ProActivo = reader.GetBoolean("pro_activo"),
                            ProFechaCreacion = reader.GetDateTime("pro_fecha_creacion")
                        };
                    }
                }
            }

            return producto;
        }

        public bool Insertar(Producto producto)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = @"INSERT INTO tbl_producto 
                                    (pro_nombre, pro_descripcion, pro_precio, pro_stock, pro_activo) 
                                    VALUES (@nombre, @descripcion, @precio, @stock, @activo)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", producto.ProNombre ?? "");
                    cmd.Parameters.AddWithValue("@descripcion", producto.ProDescripcion ?? "");
                    cmd.Parameters.AddWithValue("@precio", producto.ProPrecio);
                    cmd.Parameters.AddWithValue("@stock", producto.ProStock);
                    cmd.Parameters.AddWithValue("@activo", producto.ProActivo);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al insertar producto: " + ex.Message);
                }
            }
        }

        public bool Actualizar(Producto producto)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = @"UPDATE tbl_producto 
                                    SET pro_nombre = @nombre, 
                                        pro_descripcion = @descripcion, 
                                        pro_precio = @precio, 
                                        pro_stock = @stock, 
                                        pro_activo = @activo 
                                    WHERE pro_id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", producto.ProId);
                    cmd.Parameters.AddWithValue("@nombre", producto.ProNombre ?? "");
                    cmd.Parameters.AddWithValue("@descripcion", producto.ProDescripcion ?? "");
                    cmd.Parameters.AddWithValue("@precio", producto.ProPrecio);
                    cmd.Parameters.AddWithValue("@stock", producto.ProStock);
                    cmd.Parameters.AddWithValue("@activo", producto.ProActivo);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al actualizar producto: " + ex.Message);
                }
            }
        }

        public bool Eliminar(int id)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                MySqlTransaction transaction = null;
                try
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    string queryRelaciones = "DELETE FROM tbl_producto_categoria WHERE pro_id = @id";
                    MySqlCommand cmdRelaciones = new MySqlCommand(queryRelaciones, conn, transaction);
                    cmdRelaciones.Parameters.AddWithValue("@id", id);
                    cmdRelaciones.ExecuteNonQuery();

                    string query = "DELETE FROM tbl_producto WHERE pro_id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn, transaction);
                    cmd.Parameters.AddWithValue("@id", id);
                    bool resultado = cmd.ExecuteNonQuery() > 0;

                    transaction.Commit();
                    return resultado;
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();
                    System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                    throw new Exception("Error al eliminar producto: " + ex.Message);
                }
            }
        }

        public List<Producto> BuscarPorNombre(string nombre)
        {
            List<Producto> lista = new List<Producto>();

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT pro_id, pro_nombre, pro_descripcion, pro_precio, 
                                pro_stock, pro_activo, pro_fecha_creacion 
                                FROM tbl_producto 
                                WHERE pro_nombre LIKE @nombre
                                ORDER BY pro_nombre";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", "%" + nombre + "%");
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Producto producto = new Producto
                        {
                            ProId = reader.GetInt32("pro_id"),
                            ProNombre = reader.GetString("pro_nombre"),
                            ProDescripcion = reader.GetString("pro_descripcion"),
                            ProPrecio = reader.GetDecimal("pro_precio"),
                            ProStock = reader.GetInt32("pro_stock"),
                            ProActivo = reader.GetBoolean("pro_activo"),
                            ProFechaCreacion = reader.GetDateTime("pro_fecha_creacion")
                        };
                        lista.Add(producto);
                    }
                }
            }

            return lista;
        }

        public List<Categoria> ObtenerCategorias(int productoId)
        {
            List<Categoria> lista = new List<Categoria>();

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT c.cat_id, c.cat_nombre, c.cat_descripcion, 
                                c.cat_activa, c.cat_fecha_creacion
                                FROM tbl_categoria c
                                INNER JOIN tbl_producto_categoria pc ON c.cat_id = pc.cat_id
                                WHERE pc.pro_id = @productoId AND pc.prc_activo = 1
                                ORDER BY c.cat_nombre";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@productoId", productoId);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Categoria categoria = new Categoria
                        {
                            CatId = reader.GetInt32("cat_id"),
                            CatNombre = reader.GetString("cat_nombre"),
                            CatDescripcion = reader.GetString("cat_descripcion"),
                            CatActiva = reader.GetBoolean("cat_activa"),
                            CatFechaCreacion = reader.GetDateTime("cat_fecha_creacion")
                        };
                        lista.Add(categoria);
                    }
                }
            }

            return lista;
        }
    }
}