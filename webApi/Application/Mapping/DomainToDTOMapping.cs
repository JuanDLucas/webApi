using AutoMapper;
using webApi.Domain.DTOs;
using webApi.Domain.Models;

namespace webApi.Application.Mapping
{
    public class DomainToDTOMapping : Profile
    {
        public DomainToDTOMapping()
        {
            // CreateMap<Source, Destination>();
            CreateMap<Funcionario, FuncionarioDTO>()
                .ForMember(dest => dest.Name, m => m.MapFrom(orig => orig.nome))
                .ForMember(dest => dest.Photo, m => m.MapFrom(orig => orig.foto));
        }
    }
}
