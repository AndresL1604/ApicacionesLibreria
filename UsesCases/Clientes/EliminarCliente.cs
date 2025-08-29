using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Clientes
{
    public class EliminarCliente
    {
        private readonly IClienteRepository _repo;
        public EliminarCliente(IClienteRepository repo) { _repo = repo; }

        public async Task<bool> Ejecutar(int id, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(id, ct);
            if (entity is null) return false;

            await _repo.DeleteAsync(entity, ct);
            return true;
        }
    }
}
