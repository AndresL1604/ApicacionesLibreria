using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Devoluciones
{
    public class ObtenerDevolucionPorId
    {
        private readonly IDevolucionRepository _repo;

        public ObtenerDevolucionPorId(IDevolucionRepository repo)
        {
            _repo = repo;
        }

        public async Task<Devolucion?> Ejecutar(int id, CancellationToken ct = default)
        {
            // Nota: GetByIdAsync puede no incluir navegación Producto.
            // Si necesitas sí o sí Producto, puedes cargarlo en el controller
            // o extender el repo para incluirlo.
            return await _repo.GetByIdAsync(id, ct);
        }
    }
}
