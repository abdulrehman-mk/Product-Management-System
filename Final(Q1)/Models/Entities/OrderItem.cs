using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Final_Q1_.Models.Entities

{
    public class OrderItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderIremId { get; set; }
        public int OrderId { get; set; }// Foreign Key
        public int ProductId { get; set; }// Foreign Key
        public int Quantity { get; set; }
        public decimal subTotal { get; set; }
        // many order items belong to one product

        public Product? Product { get; set; }

        // many order items belong to one order
        public Order? Order { get; set; }

    }
}
