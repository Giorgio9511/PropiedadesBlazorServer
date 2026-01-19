using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PropiedadesBlazorServer.Modelos.DTOs
{
    public class ImagenPropiedadDTO
    {
        public int Id { get; set; }

        public string UrlImagen { get; set; }

        public int PropiedadId { get; set; }
    }
}
