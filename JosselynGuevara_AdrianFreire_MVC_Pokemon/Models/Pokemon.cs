using JosselynGuevara_AdrianFreire_MVC_Pokemon.Models.Diccionarios;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace JosselynGuevara_AdrianFreire_MVC_Pokemon.Models
{
    public class Pokemon
    {
        // Declaración de atributos
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public Tipo Tipo { get; set; }
        [Range(1,300)]
        public int NivelPoder { get; set; }
        [Required]
        public Habilidad Habilidad { get; set; }

        // Relación de muchos a uno con Entrenador

        // Clave foránea que permite crear una columna adicional que se relaciona con el Id del entrenador
        [ForeignKey("Entrenador")]
        public int EntrenadorId { get; set; }

        // Propiedad de navegación
        public virtual Entrenador Entrenador { get; set; }

    }
}