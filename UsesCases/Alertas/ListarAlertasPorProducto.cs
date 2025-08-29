using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Alertas
{
    public class ListarAlertasPorProducto
    {
        private readonly IAlertaStockRepository _repo;
        public ListarAlertasPorProducto(IAlertaStockRepository repo) { _repo = repo; }

        public async Task<IReadOnlyList<AlertaStock>> Ejecutar(int productoId, CancellationToken ct = default)
            => await _repo.ListByProductoAsync(productoId, ct);
    }
}
