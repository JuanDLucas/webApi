using webApi.Domain.DTOs;

namespace webApi.Domain.Models
{
    public interface IFuncionarioRepository
    {
        void Add(Funcionario funcionario);

        List<FuncionarioDTO> Get(int pageNumber, int pageQuantity);
        Funcionario? Get(int id);
    }
}
