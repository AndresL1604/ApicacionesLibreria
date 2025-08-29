using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Promociones
{
    public class CrearPromocion
    {
        private readonly IPromocionRepository _promos;
        private readonly IProductoRepository _productos;

        public CrearPromocion(IPromocionRepository promos, IProductoRepository productos)
        {
            _promos = promos;
            _productos = productos;
        }

        public async Task Ejecutar(Promocion p, CancellationToken ct = default)
        {
            if (p.Descuento <= 0 || p.Descuento >= 1)
                throw new ArgumentException("Descuento debe estar entre 0 y 1 (ej. 0.15).");
            if (p.FechaFin < p.FechaInicio)
                throw new ArgumentException("FechaFin no puede ser menor que FechaInicio.");
            if (p.ProductoId.HasValue)
            {
                var existe = await _productos.GetByIdAsync(p.ProductoId.Value, ct);
                if (existe is null) throw new InvalidOperationException($"ProductoId {p.ProductoId} no existe.");
            }

            await _promos.AddAsync(p, ct);
        }
    }
}
