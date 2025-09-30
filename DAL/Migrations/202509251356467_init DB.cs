namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initDB : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AdoptionRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreatedAt = c.DateTime(nullable: false),
                        Status = c.String(),
                        customer_id = c.Int(nullable: false),
                        pet_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Customers", t => t.customer_id, cascadeDelete: true)
                .ForeignKey("dbo.Pets", t => t.pet_id, cascadeDelete: true)
                .Index(t => t.customer_id)
                .Index(t => t.pet_id);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Pets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        shelter_id = c.Int(nullable: false),
                        Species = c.String(),
                        Age = c.Int(nullable: false),
                        Gender = c.String(),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Shelters", t => t.shelter_id, cascadeDelete: true)
                .Index(t => t.shelter_id);
            
            CreateTable(
                "dbo.Shelters",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Location = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AdoptionRequests", "pet_id", "dbo.Pets");
            DropForeignKey("dbo.Pets", "shelter_id", "dbo.Shelters");
            DropForeignKey("dbo.AdoptionRequests", "customer_id", "dbo.Customers");
            DropIndex("dbo.Pets", new[] { "shelter_id" });
            DropIndex("dbo.AdoptionRequests", new[] { "pet_id" });
            DropIndex("dbo.AdoptionRequests", new[] { "customer_id" });
            DropTable("dbo.Shelters");
            DropTable("dbo.Pets");
            DropTable("dbo.Customers");
            DropTable("dbo.AdoptionRequests");
        }
    }
}
