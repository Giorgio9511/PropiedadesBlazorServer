using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PropiedadesBlazorServer.Data;
using PropiedadesBlazorServer.Modelos;
using PropiedadesBlazorServer.Modelos.DTOs;
using PropiedadesBlazorServer.Repositorio.IRepository;

namespace PropiedadesBlazorServer.Repositorio
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _bd;
        private readonly IMapper _mapper;

        public CategoriaRepository(ApplicationDbContext bd, IMapper mapper)
        {
            _bd = bd;
            _mapper = mapper;
        }

        public async Task<CategoriaDTO> ActualizarCategoria(int categoriaId, CategoriaDTO categoriaDTO)
        {
            try
            {
                if(categoriaId == categoriaDTO.Id)
                {
                    //Valido para actualizar
                    Categoria categoria = await _bd.Categoria.FindAsync(categoriaDTO.Id);
                    Categoria categoriaMap = _mapper.Map<CategoriaDTO, Categoria>(categoriaDTO, categoria);
                    categoriaMap.FechaActualizacion = DateTime.Now;
                    var categoriaActualizada = _bd.Categoria.Update(categoriaMap);
                    await _bd.SaveChangesAsync();
                    return _mapper.Map<Categoria, CategoriaDTO>(categoriaActualizada.Entity);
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

        public async Task<bool> BorrarCategoria(int categoriaId)
        {
            var categoria = await _bd.Categoria.FindAsync(categoriaId);
            if(categoria != null)
            {
                _bd.Categoria.Remove(categoria);
                await _bd.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<CategoriaDTO> CrearCategoria(CategoriaDTO categoriaDTO)
        {
            Categoria categoria = _mapper.Map<CategoriaDTO, Categoria>(categoriaDTO); 
            categoria.FechaCreacion = DateTime.Now;
            var categoriaNueva = await _bd.Categoria.AddAsync(categoria);
            await _bd.SaveChangesAsync();
            return _mapper.Map<Categoria, CategoriaDTO>(categoriaNueva.Entity);
        }

        public async Task<IEnumerable<CategoriaDTO>> GetAllCategorias()
        {
            try
            {
                IEnumerable<CategoriaDTO> categoriasDTO =
                    _mapper.Map<IEnumerable<Categoria>, IEnumerable<CategoriaDTO>>(_bd.Categoria);
                return (categoriasDTO);
            }
            catch (Exception ex)
            {

                return null; ;
            }
        }

        public async Task<CategoriaDTO> GetCategoria(int categoriaId)
        {
            try
            {
                CategoriaDTO categoriaDTO =
                    _mapper.Map<Categoria, CategoriaDTO>(await _bd.Categoria.FirstOrDefaultAsync(c => c.Id == categoriaId));
                return (categoriaDTO);
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<IEnumerable<DropdownCategoriaDTO>> GetDropdownCategorias()
        {
            try
            {
                IEnumerable<DropdownCategoriaDTO> dropdownCategoriasDTO =
                    _mapper.Map<IEnumerable<Categoria>, IEnumerable<DropdownCategoriaDTO>>(_bd.Categoria);
                return (dropdownCategoriasDTO);
            }
            catch (Exception ex)
            {

                return null; ;
            }
        }

        public async Task<CategoriaDTO> NombreCategoriaExiste(string nombre, int? categoriaId = null)
        {
            try
            {
                CategoriaDTO categoriaDTO =
                    _mapper.Map<Categoria, CategoriaDTO>(await _bd.Categoria.FirstOrDefaultAsync(c => c.Id != categoriaId && c.Nombre.ToLower() == nombre.ToLower()));
                return (categoriaDTO);
            }
            catch (Exception ex)
            {

                return null;
            }
        }
    }
}
