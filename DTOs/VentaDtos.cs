using System;
using System.Collections.Generic;

namespace Aplication.DTOs
{
    public class VentaCreateDto
    {
        public int ClienteId { get; set; }
        public List<VentaItemDto> Items { get; set; } = new();
        public DateTime? Fecha { get; set; } 
        public bool UsarPrecioProducto { get; set; } = true;
    }

    public class VentaItemDto
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal? PrecioUnitario { get; set; } // opcional si UsarPrecioProducto = true
    }
}
