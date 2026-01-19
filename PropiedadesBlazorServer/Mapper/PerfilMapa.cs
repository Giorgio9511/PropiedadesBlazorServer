using AutoMapper;
using PropiedadesBlazorServer.Modelos;
using PropiedadesBlazorServer.Modelos.DTOs;

namespace PropiedadesBlazorServer.Mapper
{
    public class PerfilMapa : Profile
    {
        public PerfilMapa()
        {
            CreateMap<CategoriaDTO, Categoria>();
            CreateMap<Categoria, CategoriaDTO>();
            CreateMap<Propiedad, PropiedadDTO>().ReverseMap();
            CreateMap<Categoria, DropdownCategoriaDTO>().ReverseMap();
            CreateMap<ImagenPropiedadDTO, ImagenPropiedad>().ReverseMap();
        }
    }
}
