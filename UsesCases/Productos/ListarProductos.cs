// Aplication/UsesCases/Productos/ListarProductos.cs
using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Productos
{
    public class ListarProductos
    {
        private readonly IProductoRepository _repo;
        public ListarProductos(IProductoRepository repo) { _repo = repo; }

        public async Task<IReadOnlyList<Producto>> Ejecutar(CancellationToken ct = default)
            => await _repo.ListAsync(ct);
    }
}
