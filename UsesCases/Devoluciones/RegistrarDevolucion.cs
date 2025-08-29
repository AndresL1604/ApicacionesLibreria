using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Devoluciones
{
    public class RegistrarDevolucion
    {
        private readonly IDevolucionRepository _devoluciones;
        private readonly IVentaRepository _ventas;
        private readonly IProductoRepository _productos;

        public RegistrarDevolucion(
            IDevolucionRepository devoluciones,
            IVentaRepository ventas,
            IProductoRepository productos)
        {
            _devoluciones = devoluciones;
            _ventas = ventas;
            _productos = productos;
        }

        public async Task Ejecutar(Devolucion devolucion, CancellationToken ct = default)
        {
            if (devolucion.Cantidad <= 0)
                throw new ArgumentException("Cantidad debe ser > 0.");

            var venta = await _ventas.GetWithDetailsAsync(devolucion.VentaId, ct)
                       ?? throw new InvalidOperationException($"Venta {devolucion.VentaId} no existe.");

            var det = venta.Detalles.FirstOrDefault(d => d.ProductoId == devolucion.ProductoId)
                      ?? throw new InvalidOperationException("El producto no pertenece a la venta.");

            // total devuelto hasta ahora (sumamos Cantidad de devoluciones de esa venta/prod)
            var devs = await _devoluciones.ListAsync(d =>
                d.VentaId == devolucion.VentaId && d.ProductoId == devolucion.ProductoId, ct);
            var yaDevuelto = devs.Sum(d => d.Cantidad);

            var disponible = det.Cantidad - yaDevuelto;
            if (devolucion.Cantidad > disponible)
                throw new InvalidOperationException($"Disponible para devolver: {disponible}.");

            devolucion.Fecha = devolucion.Fecha == default ? DateTime.UtcNow : devolucion.Fecha;

            await _devoluciones.AddAsync(devolucion, ct);

            // Sumar stock devuelto
            var prod = await _productos.GetByIdAsync(devolucion.ProductoId, ct)
                      ?? throw new InvalidOperationException($"Producto {devolucion.ProductoId} no existe.");
            prod.Stock += devolucion.Cantidad;
            await _productos.UpdateAsync(prod, ct);
        }
    }
}
