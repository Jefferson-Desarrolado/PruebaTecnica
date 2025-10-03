using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.ModeloDAO;

namespace WebApplication1.Controllers
{
    public class PruebaTecnicaController : Controller
    {
        private ProductoDAO productoDAO = new ProductoDAO();
        private CategoriaDAO categoriaDAO = new CategoriaDAO();
        private ProductoCategoriaDAO productoCategoriaDAO = new ProductoCategoriaDAO();

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult Productos()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Iniciando Productos GET ===");
                var productos = productoDAO.Listar();
                System.Diagnostics.Debug.WriteLine($"Productos encontrados: {productos.Count}");
                return Json(productos, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en Productos: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return Json(new { error = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult CrearProducto(Producto producto)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Iniciando CrearProducto ===");
                System.Diagnostics.Debug.WriteLine($"Nombre: {producto.ProNombre}");
                System.Diagnostics.Debug.WriteLine($"Precio: {producto.ProPrecio}");
                System.Diagnostics.Debug.WriteLine($"Stock: {producto.ProStock}");
                System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    string errorMsg = string.Join(", ", errors);
                    System.Diagnostics.Debug.WriteLine($"Errores de validación: {errorMsg}");
                    return Json(new { success = false, mensaje = "Datos inválidos: " + errorMsg });
                }

                bool resultado = productoDAO.Insertar(producto);
                System.Diagnostics.Debug.WriteLine($"Resultado inserción: {resultado}");

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Producto creado exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al crear el producto" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en CrearProducto: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return Json(new { success = false, mensaje = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpGet]
        public JsonResult EditarProducto(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EditarProducto GET - ID: {id} ===");
                var producto = productoDAO.ObtenerPorId(id);
                if (producto == null)
                {
                    System.Diagnostics.Debug.WriteLine("Producto no encontrado");
                    return Json(new { error = "Producto no encontrado" }, JsonRequestBehavior.AllowGet);
                }
                System.Diagnostics.Debug.WriteLine($"Producto encontrado: {producto.ProNombre}");
                return Json(producto, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EditarProducto GET: {ex.Message}");
                return Json(new { error = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult EditarProducto(Producto producto)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EditarProducto POST - ID: {producto.ProId} ===");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, mensaje = "Datos inválidos: " + string.Join(", ", errors) });
                }

                bool resultado = productoDAO.Actualizar(producto);
                System.Diagnostics.Debug.WriteLine($"Resultado actualización: {resultado}");

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Producto actualizado exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al actualizar el producto" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EditarProducto POST: {ex.Message}");
                return Json(new { success = false, mensaje = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpPost]
        public JsonResult EliminarProducto(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EliminarProducto - ID: {id} ===");
                bool resultado = productoDAO.Eliminar(id);
                System.Diagnostics.Debug.WriteLine($"Resultado eliminación: {resultado}");

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Producto eliminado exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al eliminar el producto" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EliminarProducto: {ex.Message}");
                return Json(new { success = false, mensaje = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpGet]
        public JsonResult Categorias()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Iniciando Categorias GET ===");
                var categorias = categoriaDAO.Listar();
                System.Diagnostics.Debug.WriteLine($"Categorías encontradas: {categorias.Count}");
                return Json(categorias, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en Categorias: {ex.Message}");
                return Json(new { error = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult CrearCategoria(Categoria categoria)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Iniciando CrearCategoria ===");
                System.Diagnostics.Debug.WriteLine($"Nombre: {categoria.CatNombre}");
                System.Diagnostics.Debug.WriteLine($"Descripción: {categoria.CatDescripcion}");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, mensaje = "Datos inválidos: " + string.Join(", ", errors) });
                }

                bool resultado = categoriaDAO.Insertar(categoria);
                System.Diagnostics.Debug.WriteLine($"Resultado inserción: {resultado}");

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Categoría creada exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al crear la categoría" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en CrearCategoria: {ex.Message}");
                return Json(new { success = false, mensaje = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpGet]
        public JsonResult EditarCategoria(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EditarCategoria GET - ID: {id} ===");
                var categoria = categoriaDAO.ObtenerPorId(id);
                if (categoria == null)
                {
                    return Json(new { error = "Categoría no encontrada" }, JsonRequestBehavior.AllowGet);
                }
                return Json(categoria, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EditarCategoria GET: {ex.Message}");
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult EditarCategoria(Categoria categoria)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EditarCategoria POST - ID: {categoria.CatId} ===");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, mensaje = "Datos inválidos: " + string.Join(", ", errors) });
                }

                bool resultado = categoriaDAO.Actualizar(categoria);

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Categoría actualizada exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al actualizar la categoría" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EditarCategoria POST: {ex.Message}");
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult EliminarCategoria(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EliminarCategoria - ID: {id} ===");
                bool resultado = categoriaDAO.Eliminar(id);

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Categoría eliminada exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al eliminar la categoría" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EliminarCategoria: {ex.Message}");
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult ProductosCategorias()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Iniciando ProductosCategorias GET ===");
                var relaciones = productoCategoriaDAO.Listar();
                System.Diagnostics.Debug.WriteLine($"Relaciones encontradas: {relaciones.Count}");
                return Json(relaciones, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en ProductosCategorias: {ex.Message}");
                return Json(new { error = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AsignarCategoria(ProductoCategoria productoCategoria)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Iniciando AsignarCategoria ===");
                System.Diagnostics.Debug.WriteLine($"ProId: {productoCategoria.ProId}, CatId: {productoCategoria.CatId}");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, mensaje = "Datos inválidos: " + string.Join(", ", errors) });
                }

                if (productoCategoriaDAO.ExisteRelacion(productoCategoria.ProId, productoCategoria.CatId))
                {
                    return Json(new { success = false, mensaje = "Esta categoría ya está asignada al producto" });
                }

                bool resultado = productoCategoriaDAO.Insertar(productoCategoria);
                System.Diagnostics.Debug.WriteLine($"Resultado inserción: {resultado}");

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Categoría asignada exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al asignar la categoría" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en AsignarCategoria: {ex.Message}");
                return Json(new { success = false, mensaje = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpPost]
        public JsonResult EliminarProductoCategoria(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EliminarProductoCategoria - ID: {id} ===");
                bool resultado = productoCategoriaDAO.Eliminar(id);

                if (resultado)
                {
                    return Json(new { success = true, mensaje = "Relación eliminada exitosamente" });
                }
                else
                {
                    return Json(new { success = false, mensaje = "Error al eliminar la relación" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EliminarProductoCategoria: {ex.Message}");
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        public ActionResult TestConexion()
        {
            try
            {
                using (var conn = ConexionDB.ObtenerConexion())
                {
                    conn.Open();
                    return Content("Conexión exitosa a: " + conn.Database);
                }
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message + " - " + ex.StackTrace);
            }
        }
    }
}