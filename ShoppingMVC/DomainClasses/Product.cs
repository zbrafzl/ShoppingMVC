using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Policy;
using System.Web;

namespace ShoppingMVC.DomainClasses
{
    public class Product
    {
        [Key]
        public int ProdId { get; set; }
        [DisplayName("Product Name")]
        public string prodName { get; set; }
        public string category { get; set; }
        public double price { get; set; }
        public string description { get; set; }
        public DateTime createDate { get; set; }
        public int createdByUserId { get; set; }
        [ForeignKey("createdByUserId")]
        public virtual User User { get; set; }

    }
}