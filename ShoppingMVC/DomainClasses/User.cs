using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ShoppingMVC.DomainClasses
{
    public class User
    {
        [Key]
        [DisplayName("User ID")]
        public int Id { get; set; }
        [DisplayName("User Name")]
        public string name { get; set; }
        public int roleId { get; set; }
        [DisplayName("E-mail ID")]
        public string email { get; set; }
        public string password { get; set; }
        public string address { get; set; }
        public List<Cart> carts { get; set; }
        public List<Product> products { get; set; }


    }
}