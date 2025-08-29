using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Compras
{
    public class ObtenerCompraPorId
    {
        private readonly ICompraRepository _repo;
        public ObtenerCompraPorId(ICompraRepository repo) { _repo = repo; }

        public async Task<Compra?> Ejecutar(int id, CancellationToken ct = default)
            => await _repo.GetWithDetailsAsync(id, ct);
    }
}
