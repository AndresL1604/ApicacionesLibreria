// Aplication/UsesCases/Productos/CrearProducto.cs
using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Productos
{
    public class CrearProducto
    {
        private readonly IProductoRepository _repo;
        public CrearProducto(IProductoRepository repo) { _repo = repo; }

        public async Task Ejecutar(Producto entity, CancellationToken ct = default)
        {
            if (entity.Stock < 0 || entity.StockMinimo < 0)
                throw new ArgumentException("Stock/StockMinimo no pueden ser negativos.");
            if (string.IsNullOrWhiteSpace(entity.Nombre))
                throw new ArgumentException("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(entity.Categoria))
                throw new ArgumentException("Categoría es requerida.");

            // Activo = true por defecto si lo usas para borrado lógico
            if (entity.GetType().GetProperty("Activo") is not null)
                entity.GetType().GetProperty("Activo")!.SetValue(entity, true);

            await _repo.AddAsync(entity, ct);
        }
    }
}
