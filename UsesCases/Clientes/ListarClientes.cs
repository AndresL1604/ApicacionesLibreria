using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Clientes
{
    public class ListarClientes
    {
        private readonly IClienteRepository _repo;
        public ListarClientes(IClienteRepository repo) { _repo = repo; }

        public async Task<IReadOnlyList<Cliente>> Ejecutar(CancellationToken ct = default)
            => await _repo.ListAsync(ct);
    }
}
