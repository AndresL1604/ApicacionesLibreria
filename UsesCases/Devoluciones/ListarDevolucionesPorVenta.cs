using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Devoluciones
{
    public class ListarDevolucionesPorVenta
    {
        private readonly IDevolucionRepository _repo;

        public ListarDevolucionesPorVenta(IDevolucionRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<Devolucion>> Ejecutar(int ventaId, CancellationToken ct = default)
        {
            // La implementación del repo que te pasé ya incluye Producto en este método.
            return await _repo.ListByVentaAsync(ventaId, ct);
        }
    }
}
