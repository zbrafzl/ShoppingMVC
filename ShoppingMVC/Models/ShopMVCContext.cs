using ShoppingMVC.DomainClasses;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ShoppingMVC.Models
{
    public class ShopMVCContext : DbContext
    {
        public ShopMVCContext() : base("DefaultConn")
        { 

        }
        public DbSet<User> Users { get; set; } 
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }

    }
}