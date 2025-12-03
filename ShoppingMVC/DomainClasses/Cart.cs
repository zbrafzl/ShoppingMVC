using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ShoppingMVC.DomainClasses
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }
        public DateTime dated { get; set; }
        public int quantity { get; set; }
        public int createdByUserId { get; set; }
        [ForeignKey("createdByUserId")]
        public virtual User User { get; set; }
        public int purchasedProductId { get; set; }
        [ForeignKey("purchasedProductId")]
        public virtual Product Product { get; set; }
    }
}