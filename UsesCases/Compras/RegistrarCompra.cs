using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Compras
{
    public class RegistrarCompra
    {
        private readonly ICompraRepository _compras;
        private readonly IProveedorRepository _proveedores;
        private readonly IProductoRepository _productos;

        public RegistrarCompra(
            ICompraRepository compras,
            IProveedorRepository proveedores,
            IProductoRepository productos)
        {
            _compras = compras;
            _proveedores = proveedores;
            _productos = productos;
        }

        public async Task Ejecutar(Compra compra, List<DetalleCompra> detalles, CancellationToken ct = default)
        {
            if (detalles is null || detalles.Count == 0)
                throw new ArgumentException("La compra debe tener al menos un ítem.");
            if (detalles.Any(d => d.Cantidad <= 0 || d.PrecioUnitario <= 0))
                throw new ArgumentException("Cantidades y precios deben ser > 0.");

            var provOk = await _proveedores.ExistsAsync(p => p.Id == compra.ProveedorId, ct);
            if (!provOk) throw new InvalidOperationException($"ProveedorId {compra.ProveedorId} no existe.");

            decimal total = detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            compra.Total = total;
            compra.Fecha = compra.Fecha == default ? DateTime.UtcNow : compra.Fecha;
            compra.Detalles = detalles;

            await _compras.AddAsync(compra, ct);

            // Sumar stock
            foreach (var d in detalles)
            {
                var prod = await _productos.GetByIdAsync(d.ProductoId, ct)
                          ?? throw new InvalidOperationException($"Producto {d.ProductoId} no existe.");
                prod.Stock += d.Cantidad;
                await _productos.UpdateAsync(prod, ct);
            }
        }
    }
}
