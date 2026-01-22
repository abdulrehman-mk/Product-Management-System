using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Final_Q1_.Models.Entities;
using System.Collections.Generic;
namespace Final_Q1_.Models.Entities
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int ProductId { get; set; }

        [Required]
        public string? ProductName { get; set; }

        public string? Category { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        //one product many order items
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
