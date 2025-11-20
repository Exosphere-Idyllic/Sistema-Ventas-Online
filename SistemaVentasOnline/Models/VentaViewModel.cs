using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace SistemaVentasOnline.Models
{
    public class VentaViewModel
    {
        public int VentaId { get; set; }

        [Display(Name = "Fecha de Venta")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = false)]
        public DateTime FechaVenta { get; set; }

        [Display(Name = "Total")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal Total { get; set; }

        [Display(Name = "Vendedor")]
        public string VendedorNombre { get; set; }

        public List<DetalleVentaViewModel> Detalles { get; set; }

        public VentaViewModel()
        {
            Detalles = new List<DetalleVentaViewModel>();
        }
    }

    public class DetalleVentaViewModel
    {
        [Display(Name = "Producto")]
        public string ProductoNombre { get; set; }

        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Display(Name = "Precio Unitario")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal PrecioUnitario { get; set; }

        [Display(Name = "Subtotal")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal Subtotal { get; set; }
    }

    public class CrearVentaViewModel
    {
        [Required]
        [Display(Name = "Seleccione Productos")]
        public List<ItemVentaViewModel> Items { get; set; }

        public CrearVentaViewModel()
        {
            Items = new List<ItemVentaViewModel>();
        }
    }

    public class ItemVentaViewModel
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; }
        public decimal Precio { get; set; }
        public int StockDisponible { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor o igual a 0")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        public bool Seleccionado { get; set; }
    }
}