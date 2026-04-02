using System.ComponentModel.DataAnnotations;

namespace CodeFirstEFinAsp.netcoredemo.Models
{
    public class Customer
    {
        public int CustomerID { set; get; }

        [Required]
        public string CustomerName { set; get; }
        public ICollection<Product>  Products { set; get; }
    }
}
