using grpc.day1.inventoryService.Protos;
using grpc.day1.paymentService.Protos;
using grpc.day1.webapi.Models;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static grpc.day1.inventoryService.Protos.InventoryService;
using static grpc.day1.paymentService.Protos.PaymentService;

namespace grpc.day1.webapi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class OrderController : ControllerBase
  {

    [HttpPost("placeOrder")]
    public async Task<IActionResult> PlaceOrder(Order order)
    {
      var IventoryChannel = GrpcChannel.ForAddress("https://localhost:7056");
      var InventoryClient = new InventoryServiceClient(IventoryChannel);
      
      var response = await InventoryClient.DeductStockAsync(new DeductStockRequest
      {
        ProductId = order.Item.Id,
        Quantity = order.Item.Quantity
      });

      if (response is null)
        return StatusCode(StatusCodes.Status500InternalServerError, "Failed to connect to inventory service");
      if (!response.Success)
        return BadRequest(response.Message);

      var PaymentChannel = GrpcChannel.ForAddress("https://localhost:7023");
      var PaymentClient = new PaymentServiceClient(PaymentChannel);
      var paymentResponse = await PaymentClient.ProcessPaymentAsync(new ProcessPaymentRequest
      {
        UserId = order.UserId,
        Price = order.Item.Quantity * 10
      });

      if (paymentResponse is null)
        return StatusCode(StatusCodes.Status500InternalServerError, "Failed to connect to payment service");
      if (!paymentResponse.Success)
        return BadRequest(paymentResponse.Message);

      return Ok("Order placed successfully");
    }
    /*
            var InventoryChannel = GrpcChannel.ForAddress("https://localhost:7056");

      var InventoryClient = new InventoryServiceClient(InventoryChannel);


      var PaymentChannel = GrpcChannel.ForAddress("https://localhost:7023");
      var PaymentClient = new PaymentServiceClient(PaymentChannel);
      
      var response = await InventoryClient.DeductStockAsync( new DeductStockRequest
      {
        ProductId = order.Item.Id,
        Quantity = order.Item.Quantity
      });


      if (response is null)
        return StatusCode(StatusCodes.Status500InternalServerError, "Failed to connect to inventory service");
      if (!response.Success)
        return BadRequest(response.Message);

      //var paymentResponse = await PaymentClient.ProcessPaymentAsync(new ProcessPaymentRequest
      //{
      //  UserId = order.UserId,
      //  Price = 10.0 * order.Item.Quantity
      //});

      return paymentResponse is null
        ? StatusCode(StatusCodes.Status500InternalServerError, "Failed to connect to payment service")
        : paymentResponse.Success
          ? Ok("Order placed successfully")
          : BadRequest(paymentResponse.Message);
     */
  }
}
