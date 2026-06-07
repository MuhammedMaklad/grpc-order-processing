using grpc.day1.paymentService.Data;
using grpc.day1.paymentService.Protos;
using Grpc.Core;
using static grpc.day1.paymentService.Protos.PaymentService;

namespace grpc.day1.paymentService.Services
{
  public class Payment : PaymentServiceBase
  {
    private readonly ILogger<Payment> _logger;

    public Payment(ILogger<Payment> logger)
    {
      _logger = logger;
    }

    public override Task<ProcessPaymentResponse> ProcessPayment(ProcessPaymentRequest request, ServerCallContext context)
    {
      var success = PaymentData.ProcessPayment(request.UserId, request.Price);
      var response = new ProcessPaymentResponse
      {
        Success = success,
        Message = success ? "Payment processed successfully." : "Payment failed. Please try again."
      };
      return Task.FromResult(response);
    }
  }
}
