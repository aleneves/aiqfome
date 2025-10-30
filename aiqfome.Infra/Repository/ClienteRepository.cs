using aiqfome.Domain.Models;
using aiqfome.Domain.Repositories.Interfaces;
using aiqfome.Infra.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aiqfome.Infra.Repository
{
    public class ClienteRepository : BaseRepository<Cliente>, IClienteRepository
    {
        private readonly Context _context;

        public ClienteRepository(Context context) : base(context) 
        {
            _context = context;
        }
    }
}
