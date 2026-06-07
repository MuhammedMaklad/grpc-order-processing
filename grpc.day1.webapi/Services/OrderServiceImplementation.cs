using grpc.day1.inventoryService.Protos;
using grpc.day1.paymentService.Protos;
using grpc.day1.webapi.Protos;
using Grpc.Core;
using Grpc.Net.Client;
using static grpc.day1.inventoryService.Protos.InventoryService;
using static grpc.day1.paymentService.Protos.PaymentService;
using static grpc.day1.webapi.Protos.OrderService;
namespace grpc.day1.webapi.Services
{
  public class OrderServiceImplementation : OrderServiceBase
  {
    private readonly ILogger<OrderServiceImplementation> logger;

    public OrderServiceImplementation(ILogger<OrderServiceImplementation> logger)
    {
      this.logger = logger;
    }

    public async override Task<OrderResponse> ProcessOrder(OrderRequest request, ServerCallContext context)
    {
      logger.LogInformation("Process Order with Id ==> {}", request.Id);

      var InventoryChannel = GrpcChannel.ForAddress("https://localhost:7056");
      var PaymentChannel = GrpcChannel.ForAddress("https://localhost:7023");

      var InventoryClient = new InventoryServiceClient(InventoryChannel);
      var PaymentClient = new PaymentServiceClient(PaymentChannel);

      var iventoryResponse = await InventoryClient.DeductStockAsync(new DeductStockRequest
      {
        ProductId = request.Item.Id,
        Quantity = request.Item.Quantity,
      });

      if (iventoryResponse is null)
        return new OrderResponse
        {
          Success = false,
          Message = "Internal Server Error, please try again later"

        };

      if (!iventoryResponse.Success)
        return new OrderResponse
        {
          Success = false,
          Message = "Product Out of Stock"
        };

      var paymentResponse = await PaymentClient.ProcessPaymentAsync(new ProcessPaymentRequest
      {
        UserId = request.UserId,
        Price = request.Item.Quantity * 10
      });
      if (paymentResponse is null)
        return new OrderResponse
        {
          Success = false,
          Message = "Internal Server Error, please try again later"

        };

      if (!paymentResponse.Success)
        return new OrderResponse
        {
          Success = false,
          Message = "Out of Padget"
        };
      return new OrderResponse { Success = true, Message = "Process Order Successfully" };
    }
  }
}
