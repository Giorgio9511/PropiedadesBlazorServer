using PropiedadesBlazorServer.Modelos.DTOs;

namespace PropiedadesBlazorServer.Repositorio.IRepository
{
    public interface ICategoriaRepository
    {
        public Task<IEnumerable<CategoriaDTO>> GetAllCategorias();
        public Task<CategoriaDTO> GetCategoria(int categoriaId);
        public Task<CategoriaDTO> CrearCategoria(CategoriaDTO categoriaDTO);
        public Task<CategoriaDTO> ActualizarCategoria(int categoriaId, CategoriaDTO categoriaDTO);
        public Task<CategoriaDTO> NombreCategoriaExiste(string nombre, int? categoriaId = null);
        public Task<bool> BorrarCategoria(int categoriaId);
        public Task<IEnumerable<DropdownCategoriaDTO>> GetDropdownCategorias();
    }
}
