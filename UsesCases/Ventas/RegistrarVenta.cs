using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Ventas
{
    public class RegistrarVenta
    {
        private readonly IVentaRepository _ventas;
        private readonly IProductoRepository _productos;
        private readonly IClienteRepository _clientes;
        private readonly IAlertaStockRepository _alertas;

        public RegistrarVenta(
            IVentaRepository ventas,
            IProductoRepository productos,
            IClienteRepository clientes,
            IAlertaStockRepository alertas)
        {
            _ventas = ventas;
            _productos = productos;
            _clientes = clientes;
            _alertas = alertas;
        }

        public async Task Ejecutar(
            Venta venta,
            List<DetalleVenta> detalles,
            bool usarPrecioProducto,
            CancellationToken ct = default)
        {
            // 1) Validar cliente
            var cliente = await _clientes.GetByIdAsync(venta.ClienteId, ct);
            if (cliente is null) throw new InvalidOperationException($"ClienteId {venta.ClienteId} no existe.");

            // 2) Cargar y validar productos + stock
            var productosCargados = new Dictionary<int, Producto>();
            foreach (var det in detalles)
            {
                var prod = await _productos.GetByIdAsync(det.ProductoId, ct)
                           ?? throw new InvalidOperationException($"Producto {det.ProductoId} no existe.");

                if (prod.Stock < det.Cantidad)
                    throw new InvalidOperationException($"Stock insuficiente para '{prod.Nombre}'. Disponible: {prod.Stock}, solicitado: {det.Cantidad}.");

                productosCargados[prod.Id] = prod;
            }

            // 3) Calcular precios / total y actualizar stock
            decimal total = 0m;

            foreach (var det in detalles)
            {
                var prod = productosCargados[det.ProductoId];

                var precioUnit = usarPrecioProducto
                    ? prod.Precio
                    : (det.PrecioUnitario > 0 ? det.PrecioUnitario : prod.Precio);

                det.PrecioUnitario = precioUnit;

                // restar stock
                prod.Stock -= det.Cantidad;
                await _productos.UpdateAsync(prod, ct);

                total += (precioUnit * det.Cantidad);

                // generar alerta si queda bajo mínimo
                if (prod.Stock <= prod.StockMinimo)
                {
                    var alerta = new AlertaStock
                    {
                        Fecha = DateTime.UtcNow,
                        ProductoId = prod.Id,
                        Mensaje = $"Stock bajo de '{prod.Nombre}': {prod.Stock} (mínimo {prod.StockMinimo})."
                    };
                    await _alertas.AddAsync(alerta, ct);
                }
            }

            // 4) Persistir venta
            venta.Total = total;
            venta.Detalles = detalles;
            await _ventas.AddAsync(venta, ct);
        }
    }
}
