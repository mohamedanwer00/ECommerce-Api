using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.ProductModule
{
    public class Product: BaseEntity<int>
    {
        public string Name { get; set; }=default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = default!;


        //Relationships
        public int ProductTypeId { get; set; }
        public ProductType ProductType { get; set; } = null!;

        public int ProductBrantId { get; set; }
        public ProductBrant ProductBrant { get; set; } = null!;
    }
}
