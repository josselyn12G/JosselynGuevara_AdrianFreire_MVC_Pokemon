using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace JosselynGuevara_AdrianFreire_MVC_Pokemon.Models
{
    public class PokemonContext : DbContext
    {
        // Crear la base de datos 
        public PokemonContext() : base("name=PokemonContext"){}
        // Crear las tablas
        public DbSet<Pokemon> Pokemones { get; set; }
        public DbSet<Entrenador> Entrenadores { get; set; }
    }
}