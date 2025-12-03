namespace ShoppingMVC.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class init : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Carts",
                c => new
                    {
                        CartId = c.Int(nullable: false, identity: true),
                        dated = c.DateTime(nullable: false),
                        quantity = c.Int(nullable: false),
                        User_Id = c.Int(),
                    })
                .PrimaryKey(t => t.CartId)
                .ForeignKey("dbo.Users", t => t.User_Id)
                .Index(t => t.User_Id);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        ProdId = c.Int(nullable: false, identity: true),
                        prodName = c.String(),
                        category = c.String(),
                        price = c.Double(nullable: false),
                        description = c.String(),
                        createDate = c.DateTime(nullable: false),
                        createdByUserId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ProdId)
                .ForeignKey("dbo.Users", t => t.createdByUserId, cascadeDelete: true)
                .Index(t => t.createdByUserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        name = c.String(),
                        roleId = c.Int(nullable: false),
                        email = c.String(),
                        password = c.String(),
                        address = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Products", "createdByUserId", "dbo.Users");
            DropForeignKey("dbo.Carts", "User_Id", "dbo.Users");
            DropIndex("dbo.Products", new[] { "createdByUserId" });
            DropIndex("dbo.Carts", new[] { "User_Id" });
            DropTable("dbo.Users");
            DropTable("dbo.Products");
            DropTable("dbo.Carts");
        }
    }
}
