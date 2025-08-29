using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Interfaces;

namespace Aplication.UsesCases.Clientes
{
    public class ObtenerClientePorDocumento
    {
        private readonly IClienteRepository _repo;
        public ObtenerClientePorDocumento(IClienteRepository repo) { _repo = repo; }

        public async Task<Cliente?> Ejecutar(string documento, CancellationToken ct = default)
            => await _repo.GetByDocumentoAsync(documento, ct);
    }
}

