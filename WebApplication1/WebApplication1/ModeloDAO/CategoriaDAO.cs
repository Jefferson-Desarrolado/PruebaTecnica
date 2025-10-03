using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.ModeloDAO
{
    public class CategoriaDAO
    {
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT cat_id, cat_nombre, cat_descripcion, 
                                cat_activa, cat_fecha_creacion 
                                FROM tbl_categoria 
                                ORDER BY cat_nombre";

                MySqlCommand cmd = new MySqlCommand(query, conn);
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

        public Categoria ObtenerPorId(int id)
        {
            Categoria categoria = null;

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT cat_id, cat_nombre, cat_descripcion, 
                                cat_activa, cat_fecha_creacion 
                                FROM tbl_categoria 
                                WHERE cat_id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        categoria = new Categoria
                        {
                            CatId = reader.GetInt32("cat_id"),
                            CatNombre = reader.GetString("cat_nombre"),
                            CatDescripcion = reader.GetString("cat_descripcion"),
                            CatActiva = reader.GetBoolean("cat_activa"),
                            CatFechaCreacion = reader.GetDateTime("cat_fecha_creacion")
                        };
                    }
                }
            }

            return categoria;
        }

        public bool Insertar(Categoria categoria)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = @"INSERT INTO tbl_categoria 
                                    (cat_nombre, cat_descripcion, cat_activa) 
                                    VALUES (@nombre, @descripcion, @activa)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", categoria.CatNombre ?? "");
                    cmd.Parameters.AddWithValue("@descripcion", categoria.CatDescripcion ?? "");
                    cmd.Parameters.AddWithValue("@activa", categoria.CatActiva);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al insertar categoría: " + ex.Message);
                }
            }
        }

        public bool Actualizar(Categoria categoria)
        {
            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                try
                {
                    string query = @"UPDATE tbl_categoria 
                                    SET cat_nombre = @nombre, 
                                        cat_descripcion = @descripcion, 
                                        cat_activa = @activa 
                                    WHERE cat_id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", categoria.CatId);
                    cmd.Parameters.AddWithValue("@nombre", categoria.CatNombre ?? "");
                    cmd.Parameters.AddWithValue("@descripcion", categoria.CatDescripcion ?? "");
                    cmd.Parameters.AddWithValue("@activa", categoria.CatActiva);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (MySqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error MySQL: " + ex.Message);
                    throw new Exception("Error al actualizar categoría: " + ex.Message);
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

                    string queryRelaciones = "DELETE FROM tbl_producto_categoria WHERE cat_id = @id";
                    MySqlCommand cmdRelaciones = new MySqlCommand(queryRelaciones, conn, transaction);
                    cmdRelaciones.Parameters.AddWithValue("@id", id);
                    cmdRelaciones.ExecuteNonQuery();

                    string query = "DELETE FROM tbl_categoria WHERE cat_id = @id";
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
                    throw new Exception("Error al eliminar categoría: " + ex.Message);
                }
            }
        }

        public List<Producto> ObtenerProductos(int categoriaId)
        {
            List<Producto> lista = new List<Producto>();

            using (MySqlConnection conn = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT p.pro_id, p.pro_nombre, p.pro_descripcion, p.pro_precio, 
                                p.pro_stock, p.pro_activo, p.pro_fecha_creacion
                                FROM tbl_producto p
                                INNER JOIN tbl_producto_categoria pc ON p.pro_id = pc.pro_id
                                WHERE pc.cat_id = @categoriaId AND pc.prc_activo = 1
                                ORDER BY p.pro_nombre";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@categoriaId", categoriaId);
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
    }
}