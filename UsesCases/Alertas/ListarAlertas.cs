using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Alertas
{
    public class ListarAlertas
    {
        private readonly IAlertaStockRepository _repo;

        public ListarAlertas(IAlertaStockRepository repo)
        {
            _repo = repo;
        }

        // Firma flexible para permitir parámetros con nombre: desde:, hasta:, ct:
        public async Task<IReadOnlyList<AlertaStock>> Ejecutar(
            DateTime? desde = null,
            DateTime? hasta = null,
            CancellationToken ct = default)
        {
            var list = await _repo.ListAsync(ct);

            if (desde.HasValue)
                list = list.Where(a => a.Fecha >= desde.Value).ToList();

            if (hasta.HasValue)
                list = list.Where(a => a.Fecha < hasta.Value.AddDays(1)).ToList();

            return list.OrderByDescending(a => a.Fecha).ToList();
        }
    }
}
