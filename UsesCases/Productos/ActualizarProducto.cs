// Aplication/UsesCases/Productos/ActualizarProducto.cs
using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Productos
{
    public class ActualizarProducto
    {
        private readonly IProductoRepository _repo;
        public ActualizarProducto(IProductoRepository repo) { _repo = repo; }

        public async Task<bool> Ejecutar(Producto entity, CancellationToken ct = default)
        {
            var existente = await _repo.GetByIdAsync(entity.Id, ct);
            if (existente is null) return false;

            if (entity.Stock < 0 || entity.StockMinimo < 0)
                throw new ArgumentException("Stock/StockMinimo no pueden ser negativos.");
            if (string.IsNullOrWhiteSpace(entity.Nombre))
                throw new ArgumentException("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(entity.Categoria))
                throw new ArgumentException("Categoría es requerida.");

            await _repo.UpdateAsync(entity, ct);
            return true;
        }
    }
}
