using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Clientes
{
    public class ActualizarCliente
    {
        private readonly IClienteRepository _repo;
        public ActualizarCliente(IClienteRepository repo) { _repo = repo; }

        public async Task<bool> Ejecutar(int id, Cliente cliente, CancellationToken ct = default)
        {
            var original = await _repo.GetByIdAsync(id, ct);
            if (original is null) return false;

            if (original.Documento != cliente.Documento)
            {
                var docTaken = await _repo.ExistsAsync(c => c.Documento == cliente.Documento, ct);
                if (docTaken) throw new InvalidOperationException("Ya existe un cliente con ese documento.");
            }

            await _repo.UpdateAsync(cliente, ct);
            return true;
        }
    }
}
