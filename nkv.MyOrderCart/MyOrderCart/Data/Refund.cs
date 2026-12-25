using System.ComponentModel.DataAnnotations;

namespace MyOrderCart.Data
{
    public class Refund
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public double Amount { get; set; }
    }
}
