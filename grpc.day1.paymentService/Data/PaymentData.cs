namespace grpc.day1.paymentService.Data
{
  public static class PaymentData
  {
    private static List<PaymentRecord> _paymentRecords = new List<PaymentRecord>()
    {
      new PaymentRecord() { Id = 1, Balance = 100.0 },
      new PaymentRecord() { Id = 2, Balance = 200.0 },
      new PaymentRecord() { Id = 3, Balance = 300.0 },
      new PaymentRecord() { Id = 4, Balance = 400.0 },
    };

    public static List<PaymentRecord> PaymentRecords
    {
      get { return _paymentRecords; }
    }

    public static bool ProcessPayment(int userId, double amount)
    {
      var record = _paymentRecords.FirstOrDefault(r => r.Id == userId);
      if (record != null)
      {
        if (record.Balance >= amount)
        {
          record.Balance -= amount;
          return true;
        }
      }
      return false;
    }
  }
  public class PaymentRecord
  {
    public int Id { get; set; }
    public double Balance { get; set; }
  }
}
