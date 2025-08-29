using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Ventas
{
    public class ObtenerVentaPorId
    {
        private readonly IVentaRepository _repo;

        public ObtenerVentaPorId(IVentaRepository repo)
        {
            _repo = repo;
        }

        public async Task<Venta?> Ejecutar(int id, CancellationToken ct = default)
            => await _repo.GetWithDetailsAsync(id, ct); // incluye Cliente y Detalles.Producto
    }
}
