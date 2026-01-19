using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PropiedadesBlazorServer.Modelos.DTOs
{
    public class PropiedadDTO
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "El nombre debe tener entre 5 y 30 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(300, MinimumLength = 20, ErrorMessage = "El nombre debe tener entre 20 y 300 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El área es obligatoria")]
        [Range(1, 5000, ErrorMessage = "El area debe tener entre 1 y 5000")]
        public int Area { get; set; }

        [Required(ErrorMessage = "Las habitaciones son obligatorias")]
        [Range(1, 10, ErrorMessage = "Debe tener entre 1 y 10 habitaciones")]
        public int Habitaciones { get; set; }

        [Required(ErrorMessage = "Los baños son obligatorios")]
        [Range(1, 5, ErrorMessage = "Debe tener entre 1 y 5 baños")]
        public int Banios { get; set; }

        [Required(ErrorMessage = "El numero de estacionamientos es obligatorio")]
        [Range(1, 20, ErrorMessage = "Debe tener entre 1 y 20 lugares")]
        public int Estacionamiento { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        public double Precio { get; set; }

        public DateTime FechaActualizacion { get; set; }

        [Required]
        public bool Activo { get; set; }

        //Relacion con tabla
        public int CategoriaId { get; set; }

        public virtual Categoria Categoria { get; set; }

        public virtual ICollection<ImagenPropiedad> ImagenesPropiedad { get; set; }
        public List<string> UrlImagenes { get; set; }
    }
}
