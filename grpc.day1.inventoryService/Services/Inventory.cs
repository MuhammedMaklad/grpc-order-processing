using grpc.day1.inventoryService.Data;
using grpc.day1.inventoryService.Protos;
using Grpc.Core;
using static grpc.day1.inventoryService.Protos.InventoryService;

namespace grpc.day1.inventoryService.Services
{
  public class Inventory: InventoryServiceBase
  {
    private readonly ILogger<Inventory> _logger;
    public Inventory(ILogger<Inventory> logger)
    {
      _logger = logger;
    }
    public override Task<DeductStockResponse> DeductStock(DeductStockRequest request, ServerCallContext context)
    {
      _logger.LogInformation("Received DeductStock request for ProductId: {ProductId}, Quantity: {Quantity}", request.ProductId, request.Quantity);
      var success = InventoryData.DeductStock(request.ProductId, request.Quantity);
      
      return Task.FromResult(new DeductStockResponse
      {
        Success = success,
        Message = success ? "Stock deducted successfully." : "Failed to deduct stock. Insufficient quantity or item not found."
      });
    }
  }
}
