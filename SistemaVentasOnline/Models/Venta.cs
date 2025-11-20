using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaVentasOnline.Models
{
    public class Venta
    {
        [Key]
        public int VentaId { get; set; }

        [Required]
        [Display(Name = "Fecha de Venta")]
        public DateTime FechaVenta { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Total")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal Total { get; set; }

        // Relación con el usuario vendedor
        [Required]
        [Display(Name = "Vendedor")]
        public string VendedorId { get; set; }

        [ForeignKey("VendedorId")]
        public virtual ApplicationUser Vendedor { get; set; }

        // Relación con los detalles de venta
        public virtual ICollection<DetalleVenta> DetallesVenta { get; set; }

        public Venta()
        {
            DetallesVenta = new List<DetalleVenta>();
        }
    }
}