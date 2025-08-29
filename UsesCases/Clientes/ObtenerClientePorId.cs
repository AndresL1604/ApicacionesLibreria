using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Clientes
{
    public class ObtenerClientePorId
    {
        private readonly IClienteRepository _repo;
        public ObtenerClientePorId(IClienteRepository repo) { _repo = repo; }

        public async Task<Cliente?> Ejecutar(int id, CancellationToken ct = default)
            => await _repo.GetByIdAsync(id, ct);
    }
}
