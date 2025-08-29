using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Promociones
{
    public class ListarPromocionesVigentes
    {
        private readonly IPromocionRepository _promos;
        public ListarPromocionesVigentes(IPromocionRepository promos) { _promos = promos; }

        public async Task<IReadOnlyList<Promocion>> Ejecutar(DateTime? fecha = null, CancellationToken ct = default)
            => await _promos.GetVigentesAsync(fecha ?? DateTime.UtcNow, ct);
    }
}