using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Productos
{
    public class ListarProductosBajoStock
    {
        private readonly IProductoRepository _repo;

        public ListarProductosBajoStock(IProductoRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<Producto>> Ejecutar(CancellationToken ct = default)
        {
            return await _repo.GetLowStockAsync(ct);
        }
    }
}
