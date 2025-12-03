namespace ShoppingMVC.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateInCartDomainClass : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Carts", "User_Id", "dbo.Users");
            DropIndex("dbo.Carts", new[] { "User_Id" });
            RenameColumn(table: "dbo.Carts", name: "User_Id", newName: "createdByUserId");
            AddColumn("dbo.Carts", "purchasedProductId", c => c.Int(nullable: false));
            AlterColumn("dbo.Carts", "createdByUserId", c => c.Int(nullable: false));
            CreateIndex("dbo.Carts", "createdByUserId");
            CreateIndex("dbo.Carts", "purchasedProductId");
            AddForeignKey("dbo.Carts", "purchasedProductId", "dbo.Products", "ProdId", cascadeDelete: false);
            AddForeignKey("dbo.Carts", "createdByUserId", "dbo.Users", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Carts", "createdByUserId", "dbo.Users");
            DropForeignKey("dbo.Carts", "purchasedProductId", "dbo.Products");
            DropIndex("dbo.Carts", new[] { "purchasedProductId" });
            DropIndex("dbo.Carts", new[] { "createdByUserId" });
            AlterColumn("dbo.Carts", "createdByUserId", c => c.Int());
            DropColumn("dbo.Carts", "purchasedProductId");
            RenameColumn(table: "dbo.Carts", name: "createdByUserId", newName: "User_Id");
            CreateIndex("dbo.Carts", "User_Id");
            AddForeignKey("dbo.Carts", "User_Id", "dbo.Users", "Id");
        }
    }
}
