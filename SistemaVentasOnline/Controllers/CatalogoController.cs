using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SistemaVentasOnline.Models;

namespace SistemaVentasOnline.Controllers
{
    [AllowAnonymous]
    public class CatalogoController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Catalogo
        public ActionResult Index(string buscar, decimal? precioMin, decimal? precioMax)
        {
            var productos = db.Productos.Where(p => p.Activo).AsQueryable();

            // Filtro por nombre
            if (!string.IsNullOrEmpty(buscar))
            {
                productos = productos.Where(p => p.Nombre.Contains(buscar) ||
                                                 p.Descripcion.Contains(buscar));
                ViewBag.Buscar = buscar;
            }

            // Filtro por precio mínimo
            if (precioMin.HasValue)
            {
                productos = productos.Where(p => p.Precio >= precioMin.Value);
                ViewBag.PrecioMin = precioMin;
            }

            // Filtro por precio máximo
            if (precioMax.HasValue)
            {
                productos = productos.Where(p => p.Precio <= precioMax.Value);
                ViewBag.PrecioMax = precioMax;
            }

            var listaProductos = productos.OrderBy(p => p.Nombre).ToList();

            return View(listaProductos);
        }

        // GET: Catalogo/Detalle/5
        public ActionResult Detalle(int id)
        {
            var producto = db.Productos.Find(id);

            if (producto == null || !producto.Activo)
            {
                return HttpNotFound();
            }

            return View(producto);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}