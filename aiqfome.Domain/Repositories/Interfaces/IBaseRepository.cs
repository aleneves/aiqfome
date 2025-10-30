using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aiqfome.Domain.Repositories.Interfaces
{
    public interface IBaseRepository<T> where T : class
    {
        Task Adicionar(T entity);
        Task Atualizar(T entity);
        Task<T> Obter(object id);
        Task Remover(object id);        
    }
}
