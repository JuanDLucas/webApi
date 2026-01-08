using webApi.Domain.DTOs;
using webApi.Domain.Models;

namespace webApi.Infraestrutura.Repositories
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly Banco _context = new Banco();

        public void Add(Funcionario funcionario)
        {
        
            _context.Funcionarios.Add(funcionario);
            _context.SaveChanges();
        }

        public List<FuncionarioDTO> Get(int pageNumber, int pageQuantity)
        {
            return _context.Funcionarios.Skip(pageNumber * pageQuantity)
                .Take(pageQuantity)
                .Select( b =>
                new FuncionarioDTO()
                {
                    Id = b.id,
                    Name = b.nome,
                    Photo = b.foto
                }).ToList();
        }

        public Funcionario? Get(int id)
        {
            return _context.Funcionarios.Find(id);
        }

       
    }
}

