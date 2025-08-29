using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Interfaces;

namespace Aplication.UsesCases.Productos
{
    public class EliminarODesactivarProducto
    {
        private readonly IProductoRepository _productos;
        private readonly IVentaRepository _ventas;
        private readonly ICompraRepository _compras;

        public EliminarODesactivarProducto(
            IProductoRepository productos,
            IVentaRepository ventas,
            ICompraRepository compras)
        {
            _productos = productos;
            _ventas = ventas;
            _compras = compras;
        }

        public async Task<bool> Ejecutar(int productoId, CancellationToken ct = default)
        {
            var prod = await _productos.GetByIdAsync(productoId, ct);
            if (prod is null) return false;

            // ¿Tiene historial?
            var usadoEnVentas = await _ventas.ExistsAsync(v => v.Detalles.Any(d => d.ProductoId == productoId), ct);
            var usadoEnCompras = await _compras.ExistsAsync(c => c.Detalles.Any(d => d.ProductoId == productoId), ct);

            if (usadoEnVentas || usadoEnCompras)
            {
                // Desactivar (si usas borrado lógico)
                var prop = prod.GetType().GetProperty("Activo");
                if (prop is null) return false; // no tienes borrado lógico
                prop.SetValue(prod, false);
                await _productos.UpdateAsync(prod, ct);
                return true;
            }

            await _productos.DeleteAsync(prod, ct); // sin historial: borrar
            return true;
        }
    }
}
