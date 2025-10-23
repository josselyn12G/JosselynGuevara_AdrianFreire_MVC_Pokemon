namespace JosselynGuevara_AdrianFreire_MVC_Pokemon.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Entrenadors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreEntrenador = c.String(nullable: false),
                        Region = c.String(nullable: false),
                        Edad = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Pokemons",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false),
                        Tipo = c.Int(nullable: false),
                        NivelPoder = c.Int(nullable: false),
                        Habilidad = c.Int(nullable: false),
                        EntrenadorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Entrenadors", t => t.EntrenadorId, cascadeDelete: true)
                .Index(t => t.EntrenadorId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Pokemons", "EntrenadorId", "dbo.Entrenadors");
            DropIndex("dbo.Pokemons", new[] { "EntrenadorId" });
            DropTable("dbo.Pokemons");
            DropTable("dbo.Entrenadors");
        }
    }
}
