using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Productos
{
    public class BuscarProductos
    {
        private readonly IProductoRepository _repo;

        public BuscarProductos(IProductoRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<Producto>> Ejecutar(string texto, CancellationToken ct = default)
        {
            return await _repo.SearchAsync(texto, ct);
        }
    }
}
