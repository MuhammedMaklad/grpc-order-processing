namespace grpc.day1.webapi.Models
{
  public class Order
  {
    public int Id { get; set; }
    public int UserId { get; set; }
    public OrderItem Item { get; set; }
  }
  public class OrderItem
  {
    public int Id { get; set; }
    public int Quantity { get; set; }
  }
}
