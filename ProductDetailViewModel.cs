using System.Collections.Generic;
using Tra_Luoi.Models;

namespace Tra_Luoi.ViewModels
{
    public class ProductDetailViewModel
    {
        public Product Product { get; set; }

        public List<Topping> Toppings { get; set; }
    }
}
