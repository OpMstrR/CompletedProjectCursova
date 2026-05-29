using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerDB.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Category { get; set; }

        public string SubCategory { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public string ImagePath { get; set; }

        public string ShopType { get; set; }
    }
}