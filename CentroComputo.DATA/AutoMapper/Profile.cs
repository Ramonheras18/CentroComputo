using AutoMapper;
using EIN.DTOS;
using EIN.Entidades;


namespace CentroComputo.DATA.AutoMapper
   
{
    public class AutoMapperProfile:Profile 
    {
        public AutoMapperProfile()
        {
            CreateMap<GeneracionSetDTO, GeneracionEntity>()
            .ForMember(campo => campo.EstaActivo, asignar => asignar.MapFrom(ValidateOptionsResult => true));
             CreateMap<GeneracionEntity, GeneracionGetDTO>();

            CreateMap<GrupoSetDto, GrupoEntity>()
                .ForMember(campo => campo.EstaActivo, asignar => asignar.MapFrom(valor => true));

            CreateMap<GrupoEntity,GrupoGetDto>()
                .ForMember(campo=> campo.NombreGeneracion, asignar=> asignar.MapFrom(valor=>valor.Generacion.Nombre));

        }
    }
}