// Aplication/UsesCases/Productos/ObtenerProductoPorId.cs
using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Productos
{
    public class ObtenerProductoPorId
    {
        private readonly IProductoRepository _repo;
        public ObtenerProductoPorId(IProductoRepository repo) { _repo = repo; }

        public async Task<Producto?> Ejecutar(int id, CancellationToken ct = default)
            => await _repo.GetByIdAsync(id, ct);
    }
}
