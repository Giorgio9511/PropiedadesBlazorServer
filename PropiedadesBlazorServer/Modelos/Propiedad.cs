using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PropiedadesBlazorServer.Modelos
{
    public class Propiedad
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public int Area { get; set; }
        
        [Required]
        public int Habitaciones { get; set; }

        [Required]
        public int Banios { get; set; }

        [Required]
        public int Estacionamiento { get; set; }

        [Required]
        public double Precio { get; set; }

        [Required]
        public bool Activo { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; }

        //Relacion con tabla
        public int CategoriaId { get; set; }
        [ForeignKey("CategoriaId")]
        public virtual Categoria Categoria { get; set; }

        public virtual ICollection<ImagenPropiedad> ImagenesPropiedad { get; set; }
    }
}
