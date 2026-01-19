using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PropiedadesBlazorServer.Data;
using PropiedadesBlazorServer.Modelos;
using PropiedadesBlazorServer.Modelos.DTOs;
using PropiedadesBlazorServer.Repositorio.IRepository;

namespace PropiedadesBlazorServer.Repositorio
{
    public class PropiedadRepository : IPropiedadRepository
    {
        private readonly ApplicationDbContext _bd;
        private readonly IMapper _mapper;

        public PropiedadRepository(ApplicationDbContext bd, IMapper mapper)
        {
            _bd = bd;
            _mapper = mapper;
        }

        public async Task<PropiedadDTO> ActualizarPropiedad(int propiedadId, PropiedadDTO propiedadDTO)
        {
            try
            {
                if (propiedadId == propiedadDTO.Id)
                {
                    //Valido para actualizar
                    Propiedad propiedad = await _bd.Propiedad.FindAsync(propiedadDTO.Id);
                    Propiedad propiedadMap = _mapper.Map<PropiedadDTO, Propiedad>(propiedadDTO, propiedad);
                    propiedadMap.FechaActualizacion = DateTime.Now;
                    var propiedadActualizada = _bd.Propiedad.Update(propiedadMap);
                    await _bd.SaveChangesAsync();
                    return _mapper.Map<Propiedad, PropiedadDTO>(propiedadActualizada.Entity);
                }
                else
                {
                    //Invalido
                    return null;
                }
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<bool> BorrarPropiedad(int propiedadId)
        {
            var propiedad = await _bd.Propiedad.FindAsync(propiedadId);
            if (propiedad != null)
            {
                var imagenes = await _bd.ImagenPropiedad.Where(x => x.PropiedadId == propiedadId).ToListAsync();
                _bd.ImagenPropiedad.RemoveRange(imagenes);


                _bd.Propiedad.Remove(propiedad);
                await _bd.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<PropiedadDTO> CrearPropiedad(PropiedadDTO propiedadDTO)
        {
            Propiedad propiedad = _mapper.Map<PropiedadDTO, Propiedad>(propiedadDTO);
            propiedad.FechaCreacion = DateTime.Now;
            var propiedadNueva = await _bd.Propiedad.AddAsync(propiedad);
            await _bd.SaveChangesAsync();
            return _mapper.Map<Propiedad, PropiedadDTO>(propiedadNueva.Entity);
        }

        public async Task<IEnumerable<PropiedadDTO>> GetAllPropiedades()
        {
            //Version 1
            //try
            //{
            //    IEnumerable<PropiedadDTO> propiedadesDTO =
            //        _mapper.Map<IEnumerable<Propiedad>, IEnumerable<PropiedadDTO>>(_bd.Propiedad);
            //    return (propiedadesDTO);
            //}
            //catch (Exception ex)
            //{

            //    return null;
            //}

            try
            {
                IEnumerable<PropiedadDTO> propiedadesDTO =
                    _mapper.Map<IEnumerable<Propiedad>, IEnumerable<PropiedadDTO>>
                    (_bd.Propiedad.Include(x => x.ImagenesPropiedad).Include(c => c.Categoria));
                return propiedadesDTO;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<PropiedadDTO> GetPropiedad(int propiedadId)
        {
            try
            {
                PropiedadDTO propiedadDTO =
                    _mapper.Map<Propiedad, PropiedadDTO>(await _bd.Propiedad.FirstOrDefaultAsync(c => c.Id == propiedadId));
                return (propiedadDTO);
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<PropiedadDTO> NombrePropiedadExiste(string nombre)
        {
            try
            {
                PropiedadDTO propiedadDTO =
                    _mapper.Map<Propiedad, PropiedadDTO>(await _bd.Propiedad.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower()));
                return (propiedadDTO);
            }
            catch (Exception ex)
            {

                return null;
            }
        }
    }
}
