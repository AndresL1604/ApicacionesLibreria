using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Proveedores
{
    public class ActualizarProveedor
    {
        private readonly IProveedorRepository _repo;
        public ActualizarProveedor(IProveedorRepository repo) { _repo = repo; }

        public async Task<bool> Ejecutar(int id, Proveedor proveedor, CancellationToken ct = default)
        {
            var original = await _repo.GetByIdAsync(id, ct);
            if (original is null) return false;

            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                throw new ArgumentException("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(proveedor.Documento))
                throw new ArgumentException("Documento es requerido.");

            if (!string.Equals(original.Documento, proveedor.Documento, StringComparison.OrdinalIgnoreCase))
            {
                var docTaken = await _repo.ExistsAsync(p => p.Documento == proveedor.Documento, ct);
                if (docTaken) throw new InvalidOperationException("Ya existe un proveedor con ese documento.");
            }

            await _repo.UpdateAsync(proveedor, ct);
            return true;
        }
    }
}
