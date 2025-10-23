using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Web;

namespace JosselynGuevara_AdrianFreire_MVC_Pokemon.Models
{
    public class Entrenador
    {
        // Declaración de atributos
        [Key]
        public int Id { get; set; }
        [Required]
        public string NombreEntrenador { get; set; }
        [Required]
        public string Region { get; set; }
        [Range(10,80)]
        public int Edad { get; set; }

        // Relación de uno a muchos con Pokémon
        public virtual ICollection<Pokemon> Pokemones { get; set; }

    }
}