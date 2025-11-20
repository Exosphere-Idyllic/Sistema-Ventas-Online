using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity;
using System.Data.Entity;
using System.Web.Mvc;
using SistemaVentasOnline.Models;

namespace SistemaVentasOnline.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class VentasController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Ventas
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var isAdmin = User.IsInRole("Administrador");

            List<VentaViewModel> ventas;

            if (isAdmin)
            {
                // Administrador ve todas las ventas
                ventas = db.Ventas
                    .Include(v => v.Vendedor)
                    .Include(v => v.DetallesVenta.Select(d => d.Producto))
                    .OrderByDescending(v => v.FechaVenta)
                    .Select(v => new VentaViewModel
                    {
                        VentaId = v.VentaId,
                        FechaVenta = v.FechaVenta,
                        Total = v.Total,
                        VendedorNombre = v.Vendedor.UserName
                    })
                    .ToList();
            }
            else
            {
                // Vendedor solo ve sus ventas
                ventas = db.Ventas
                    .Where(v => v.VendedorId == userId)
                    .Include(v => v.Vendedor)
                    .Include(v => v.DetallesVenta.Select(d => d.Producto))
                    .OrderByDescending(v => v.FechaVenta)
                    .Select(v => new VentaViewModel
                    {
                        VentaId = v.VentaId,
                        FechaVenta = v.FechaVenta,
                        Total = v.Total,
                        VendedorNombre = v.Vendedor.UserName
                    })
                    .ToList();
            }

            return View(ventas);
        }

        // GET: Ventas/Details/5
        public ActionResult Details(int id)
        {
            var userId = User.Identity.GetUserId();
            var isAdmin = User.IsInRole("Administrador");

            var venta = db.Ventas
                .Include(v => v.Vendedor)
                .Include(v => v.DetallesVenta.Select(d => d.Producto))
                .FirstOrDefault(v => v.VentaId == id);

            if (venta == null)
            {
                return HttpNotFound();
            }

            // Verificar que el vendedor solo vea sus propias ventas
            if (!isAdmin && venta.VendedorId != userId)
            {
                return new HttpUnauthorizedResult();
            }

            var ventaViewModel = new VentaViewModel
            {
                VentaId = venta.VentaId,
                FechaVenta = venta.FechaVenta,
                Total = venta.Total,
                VendedorNombre = venta.Vendedor.UserName,
                Detalles = venta.DetallesVenta.Select(d => new DetalleVentaViewModel
                {
                    ProductoNombre = d.Producto.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Subtotal
                }).ToList()
            };

            return View(ventaViewModel);
        }

        // GET: Ventas/Create
        public ActionResult Create()
        {
            var productos = db.Productos
                .Where(p => p.Activo && p.Stock > 0)
                .Select(p => new ItemVentaViewModel
                {
                    ProductoId = p.ProductoId,
                    ProductoNombre = p.Nombre,
                    Precio = p.Precio,
                    StockDisponible = p.Stock,
                    Cantidad = 0,
                    Seleccionado = false
                })
                .ToList();

            var modelo = new CrearVentaViewModel
            {
                Items = productos
            };

            return View(modelo);
        }

        // POST: Ventas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CrearVentaViewModel modelo)
        {
            var itemsSeleccionados = modelo.Items.Where(i => i.Seleccionado && i.Cantidad > 0).ToList();

            if (!itemsSeleccionados.Any())
            {
                ModelState.AddModelError("", "Debe seleccionar al menos un producto con cantidad mayor a 0.");
                return View(modelo);
            }

            // Validar stock disponible
            foreach (var item in itemsSeleccionados)
            {
                var producto = db.Productos.Find(item.ProductoId);
                if (producto == null || producto.Stock < item.Cantidad)
                {
                    ModelState.AddModelError("", $"Stock insuficiente para el producto: {item.ProductoNombre}");
                    return View(modelo);
                }
            }

            // Crear la venta
            var venta = new Venta
            {
                FechaVenta = DateTime.Now,
                VendedorId = User.Identity.GetUserId(),
                Total = 0
            };

            decimal total = 0;

            foreach (var item in itemsSeleccionados)
            {
                var producto = db.Productos.Find(item.ProductoId);

                var detalle = new DetalleVenta
                {
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio
                };

                venta.DetallesVenta.Add(detalle);
                total += detalle.Subtotal;

                // Actualizar stock
                producto.Stock -= item.Cantidad;
            }

            venta.Total = total;
            db.Ventas.Add(venta);
            db.SaveChanges();

            TempData["Success"] = "Venta registrada exitosamente.";
            return RedirectToAction("Details", new { id = venta.VentaId });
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