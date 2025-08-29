using Domain.Interfaces;

namespace Aplication.UsesCases.Promociones
{
    public class ActualizarPromocion
    {
        private readonly IPromocionRepository _promos;
        private readonly IProductoRepository _productos;

        public ActualizarPromocion(IPromocionRepository promos, IProductoRepository productos)
        {
            _promos = promos;
            _productos = productos;
        }

        public async Task<bool> Ejecutar(
            int id,
            string nombre,
            decimal descuento,
            DateTime fechaInicio,
            DateTime fechaFin,
            int? productoId,
            CancellationToken ct = default)
        {
            var entity = await _promos.GetByIdAsync(id, ct);
            if (entity is null) return false;

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("Nombre es requerido.");
            if (descuento <= 0 || descuento >= 1)
                throw new ArgumentException("Descuento debe estar entre 0 y 1 (ej. 0.15).");
            if (fechaFin < fechaInicio)
                throw new ArgumentException("FechaFin no puede ser menor que FechaInicio.");

            if (productoId.HasValue)
            {
                var prod = await _productos.GetByIdAsync(productoId.Value, ct);
                if (prod is null) throw new InvalidOperationException($"ProductoId {productoId} no existe.");
            }

            entity.Nombre = nombre;
            entity.Descuento = descuento;
            entity.FechaInicio = fechaInicio;
            entity.FechaFin = fechaFin;
            entity.ProductoId = productoId;

            await _promos.UpdateAsync(entity, ct);
            return true;
        }
    }
}
