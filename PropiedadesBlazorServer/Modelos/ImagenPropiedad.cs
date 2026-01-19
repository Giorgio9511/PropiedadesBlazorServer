using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PropiedadesBlazorServer.Modelos
{
    public class ImagenPropiedad
    {
        [Key]
        public int Id { get; set; }

        public string UrlImagen { get; set; }

        public int PropiedadId { get; set; }
        [ForeignKey("PropiedadId")]
        public virtual Propiedad Propiedad { get; set; }
    }
}
