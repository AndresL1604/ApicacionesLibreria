using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Clientes
{
    public class CrearCliente
    {
        private readonly IClienteRepository _repo;
        public CrearCliente(IClienteRepository repo) { _repo = repo; }

        public async Task<Cliente> Ejecutar(Cliente cliente, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new ArgumentException("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(cliente.Documento))
                throw new ArgumentException("Documento es requerido.");

            var exists = await _repo.ExistsAsync(c => c.Documento == cliente.Documento, ct);
            if (exists) throw new InvalidOperationException("Ya existe un cliente con ese documento.");

            await _repo.AddAsync(cliente, ct);
            return cliente;
        }
    }
}
