using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Proveedores
{
    public class ListarProveedores
    {
        private readonly IProveedorRepository _repo;
        public ListarProveedores(IProveedorRepository repo) { _repo = repo; }

        public async Task<IReadOnlyList<Proveedor>> Ejecutar(CancellationToken ct = default)
            => await _repo.ListAsync(ct);
    }
}
