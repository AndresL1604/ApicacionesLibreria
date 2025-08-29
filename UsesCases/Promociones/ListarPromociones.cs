using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Promociones
{
    public class ListarPromociones
    {
        private readonly IPromocionRepository _repo;
        public ListarPromociones(IPromocionRepository repo) { _repo = repo; }

        public async Task<IReadOnlyList<Promocion>> Ejecutar(CancellationToken ct = default)
            => await _repo.ListAsync(ct);
    }
}
