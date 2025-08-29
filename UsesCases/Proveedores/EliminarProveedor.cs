using Domain.Interfaces;

namespace Aplication.UsesCases.Proveedores
{
    public class EliminarProveedor
    {
        private readonly IProveedorRepository _repo;
        public EliminarProveedor(IProveedorRepository repo) { _repo = repo; }

        public async Task<bool> Ejecutar(int id, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity is null) return false;

            await _repo.DeleteAsync(entity, ct);
            return true;
        }
    }
}
