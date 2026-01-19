using System.ComponentModel.DataAnnotations;

namespace PropiedadesBlazorServer.Modelos.DTOs
{
    public class CategoriaDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escriba el nombre de la categoría")]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }
    }
}
