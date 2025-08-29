using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Proveedores
{
    public class ObtenerProveedorPorId
    {
        private readonly IProveedorRepository _repo;
        public ObtenerProveedorPorId(IProveedorRepository repo) { _repo = repo; }

        public async Task<Proveedor?> Ejecutar(int id, CancellationToken ct = default)
            => await _repo.GetByIdAsync(id, ct);
    }
}
