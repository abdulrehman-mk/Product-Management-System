
namespace Final_Q1_.Models.Entities

{
    public class Order
    {
      public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }// Foreign Key
        public string? Status { get; set; }
        public Decimal TotalAmount { get; set; }
        // many orders belong to one customer
        public Customer? Customer { get; set; }
        //one order has many order items
        public ICollection<OrderItem>? OrderItems { get; set; }
        //one order has one shipment
        public Shipment? Shipment { get; set; }



    }
}
