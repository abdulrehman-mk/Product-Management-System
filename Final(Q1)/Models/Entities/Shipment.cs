using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Final_Q1_.Models.Entities
{
    public class Shipment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int ShipmentId { get; set; }
        public int OrderId { get; set; }// Foreign Key
        public DateTime? ShipmentDate { get; set; }
        public string? Carrier { get; set; }
        public string? TrackingNumber { get; set; }
        // one shipment belongs to one order
        public Order? Order { get; set; }
    }
}
