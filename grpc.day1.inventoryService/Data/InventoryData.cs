namespace grpc.day1.inventoryService.Data
{
  public static class InventoryData
  {
    private static List<IventoryItem> _inventoryItems = new List<IventoryItem>()
    {
      new IventoryItem() { Id = 1, Quantity = 10 },
      new IventoryItem() { Id = 2, Quantity = 5 },
      new IventoryItem() { Id = 3, Quantity = 4 },
      new IventoryItem() { Id = 4, Quantity = 9 },
      new IventoryItem() { Id = 5, Quantity = 8 },
    };

    public static List<IventoryItem> InventoryItems
    {
      get { return _inventoryItems; } 
    }

    public static bool DeductStock(int itemId, int quantity)
    {
      var item = _inventoryItems.FirstOrDefault(i => i.Id == itemId);
      if (item != null)
      {
        if (item.Quantity >= quantity)
        {
          item.Quantity -= quantity;
          return true;
        }
      }
      return false;
    }
  }
  public class IventoryItem
  {
    public int Id { get; set; }
    public int Quantity { get; set; }
  }
}

