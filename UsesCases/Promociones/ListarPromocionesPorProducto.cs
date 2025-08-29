using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Promociones
{
    public class ListarPromocionesPorProducto
    {
        private readonly IPromocionRepository _promos;
        public ListarPromocionesPorProducto(IPromocionRepository promos) { _promos = promos; }

        public async Task<IReadOnlyList<Promocion>> Ejecutar(int productoId, CancellationToken ct = default)
            => await _promos.GetByProductoAsync(productoId, ct);
    }
}
