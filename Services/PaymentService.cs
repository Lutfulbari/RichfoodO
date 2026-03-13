using System.Threading.Tasks;

namespace Richfood.Services
{
    public class PaymentService
    {
        // Placeholder for payment provider integration (Stripe, PayPal, etc.)
        public Task<string> CreatePaymentAsync(decimal amount)
        {
            // Return a fake client secret or payment id for front-end
            return Task.FromResult("fake_payment_id");
        }
    }
}
