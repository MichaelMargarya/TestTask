using System;
using System.Collections.Generic;
using System.Text;

namespace ProductCategoryApi.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; } 
        public decimal Price { get; set; }

        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}
