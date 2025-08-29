using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Compras
{
    public class ListarCompras
    {
        private readonly ICompraRepository _repo;
        public ListarCompras(ICompraRepository repo) { _repo = repo; }

        public async Task<IReadOnlyList<Compra>> Ejecutar(DateTime? desde, DateTime? hasta, CancellationToken ct = default)
        {
            var list = await _repo.ListAsync(ct);

            if (desde.HasValue)
                list = list.Where(c => c.Fecha >= desde.Value).ToList();

            if (hasta.HasValue)
                list = list.Where(c => c.Fecha < hasta.Value.AddDays(1)).ToList();

            return list.OrderByDescending(c => c.Fecha).ToList();
        }
    }
}
