using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Ventas
{
    public class ListarVentas
    {
        private readonly IVentaRepository _repo;
        public ListarVentas(IVentaRepository repo) { _repo = repo; }

        public async Task<IReadOnlyList<Venta>> Ejecutar(DateTime? desde, DateTime? hasta, CancellationToken ct = default)
        {
            var list = await _repo.ListAsync(ct);

            if (desde.HasValue)
                list = list.Where(v => v.Fecha >= desde.Value).ToList();

            if (hasta.HasValue)
                list = list.Where(v => v.Fecha < hasta.Value.AddDays(1)).ToList();

            return list.OrderByDescending(v => v.Fecha).ToList();
        }
    }
}
