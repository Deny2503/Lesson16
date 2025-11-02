namespace Lesson16.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public User User { get; set; } = new();
        public List<OrderItem> Items { get; set; } = new();
    }
}
