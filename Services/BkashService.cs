using System.Threading.Tasks;

namespace Richfood.Services
{
    public class BkashOptions
    {
        public string MerchantId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ApiBaseUrl { get; set; }
    }

    public class BkashService
    {
        private readonly BkashOptions _options;

        public BkashService(BkashOptions options)
        {
            _options = options;
        }

        // Placeholder: In real integration, call bKash APIs to create payment request and verify transaction
        public Task<string> CreatePaymentRequest(decimal amount, string orderId)
        {
            // Return a fake payment reference
            return Task.FromResult($"BKASH-{orderId}-{System.Guid.NewGuid()}");
        }

        public Task<bool> VerifyPayment(string paymentReference)
        {
            // Placeholder verification
            return Task.FromResult(true);
        }
    }
}
