using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Proveedores
{
    public class CrearProveedor
    {
        private readonly IProveedorRepository _repo;
        public CrearProveedor(IProveedorRepository repo) { _repo = repo; }

        public async Task<Proveedor> Ejecutar(Proveedor proveedor, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                throw new ArgumentException("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(proveedor.Documento))
                throw new ArgumentException("Documento es requerido.");

            var exists = await _repo.ExistsAsync(p => p.Documento == proveedor.Documento, ct);
            if (exists) throw new InvalidOperationException("Ya existe un proveedor con ese documento.");

            await _repo.AddAsync(proveedor, ct);
            return proveedor;
        }
    }
}
