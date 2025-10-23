namespace JosselynGuevara_AdrianFreire_MVC_Pokemon.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<JosselynGuevara_AdrianFreire_MVC_Pokemon.Models.PokemonContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(JosselynGuevara_AdrianFreire_MVC_Pokemon.Models.PokemonContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
