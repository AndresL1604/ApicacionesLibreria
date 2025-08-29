using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Proveedores
{
    public class ObtenerProveedorPorDocumento
    {
        private readonly IProveedorRepository _repo;
        public ObtenerProveedorPorDocumento(IProveedorRepository repo) { _repo = repo; }

        public async Task<Proveedor?> Ejecutar(string documento, CancellationToken ct = default)
            => await _repo.GetByDocumentoAsync(documento, ct);
    }
}
