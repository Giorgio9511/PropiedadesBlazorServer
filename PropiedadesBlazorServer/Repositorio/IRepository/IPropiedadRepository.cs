using PropiedadesBlazorServer.Modelos.DTOs;

namespace PropiedadesBlazorServer.Repositorio.IRepository
{
    public interface IPropiedadRepository
    {
        public Task<IEnumerable<PropiedadDTO>> GetAllPropiedades();
        public Task<PropiedadDTO> GetPropiedad(int propiedadId);
        public Task<PropiedadDTO> CrearPropiedad(PropiedadDTO propiedadDTO);
        public Task<PropiedadDTO> ActualizarPropiedad(int propiedadId, PropiedadDTO propiedadDTO);
        public Task<PropiedadDTO> NombrePropiedadExiste(string nombre);
        public Task<bool> BorrarPropiedad(int propiedadId);
        //public Task<IEnumerable<PropiedadDTO>> GetDropdownPropiedads();
    }
}
