using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PropiedadesBlazorServer.Data;
using PropiedadesBlazorServer.Modelos;
using PropiedadesBlazorServer.Modelos.DTOs;
using PropiedadesBlazorServer.Repositorio.IRepository;

namespace PropiedadesBlazorServer.Repositorio
{
    public class ImagenPropiedadRepository : IImagenPropiedadRepository
    {
        private readonly ApplicationDbContext _bd;
        private readonly IMapper _mapper;

        public ImagenPropiedadRepository(ApplicationDbContext bd, IMapper mapper)
        {
            _bd = bd;
            _mapper = mapper;
        }

        public async Task<int> BorrarPropiedadImagenPorIdImagen(int imagenId)
        {
            var imagen = await _bd.ImagenPropiedad.FindAsync(imagenId);
            _bd.ImagenPropiedad.Remove(imagen);
            return await _bd.SaveChangesAsync();
        }

        public async Task<int> BorrarPropiedadImagenPorIdPropiedad(int propiedadId)
        {
            var listaImagenes = await _bd.ImagenPropiedad.Where(x => x.PropiedadId == propiedadId).ToListAsync();
            _bd.ImagenPropiedad.RemoveRange(listaImagenes);
            return await _bd.SaveChangesAsync();
        }

        public async Task<int> BorrarPropiedadImagenPorUrlImagen(string imagenUrl)
        {
            var imagen = await _bd.ImagenPropiedad.FirstOrDefaultAsync(x => x.UrlImagen.ToLower() == imagenUrl.ToLower());

            if(imagen == null)
            {
                return 0;
            }

            _bd.ImagenPropiedad.Remove(imagen);
            return await _bd.SaveChangesAsync();
        }

        public async Task<int> CrearPropiedadImagen(ImagenPropiedadDTO imagenDTO)
        {
            var imagen = _mapper.Map<ImagenPropiedadDTO, ImagenPropiedad>(imagenDTO);
            await _bd.ImagenPropiedad.AddAsync(imagen);
            return await _bd.SaveChangesAsync();
        }

        public async Task<IEnumerable<ImagenPropiedadDTO>> GetImagenesPropiedad(int propiedadId)
        {
            return _mapper.Map<IEnumerable<ImagenPropiedad>, IEnumerable<ImagenPropiedadDTO>>(
                await _bd.ImagenPropiedad.Where(x => x.Id == propiedadId).ToListAsync());
        }
    }
}
