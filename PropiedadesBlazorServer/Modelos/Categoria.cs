using System.ComponentModel.DataAnnotations;

namespace PropiedadesBlazorServer.Modelos
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; }

        //Relacion con tablas
        public virtual ICollection<Propiedad> Propiedades { get; set; }
    }
}
