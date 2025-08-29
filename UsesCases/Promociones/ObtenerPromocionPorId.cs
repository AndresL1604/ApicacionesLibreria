using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Promociones
{
    public class ObtenerPromocionPorId
    {
        private readonly IPromocionRepository _repo;
        public ObtenerPromocionPorId(IPromocionRepository repo) { _repo = repo; }

        public async Task<Promocion?> Ejecutar(int id, CancellationToken ct = default)
            => await _repo.GetByIdAsync(id, ct);
    }
}
