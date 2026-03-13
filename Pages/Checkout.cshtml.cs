using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Richfood.Services;
using Richfood.Repositories;
using Richfood.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;

namespace Richfood.Pages
{
    [Authorize]
    public class CheckoutModel : PageModel
    {
        private readonly CartService _cart;
        private readonly IUnitOfWork _uow;
        private readonly BkashService _bkash;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailSender _emailSender;
        private readonly ILogger<CheckoutModel> _logger;

        public CheckoutModel(CartService cart, IUnitOfWork uow, BkashService bkash, UserManager<ApplicationUser> userManager, EmailSender emailSender, ILogger<CheckoutModel> logger)
        {
            _cart = cart;
            _uow = uow;
            _bkash = bkash;
            _userManager = userManager;
            _emailSender = emailSender;
            _logger = logger;
        }

        [BindProperty]
        public PaymentMethod SelectedPaymentMethod { get; set; }

        [BindProperty]
        public string FullName { get; set; }

        [BindProperty]
        public string Phone { get; set; }

        [BindProperty]
        public string Address { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var items = _cart.GetCart();
            if (items == null || items.Count == 0) return RedirectToPage("/Cart");

            var user = await _userManager.GetUserAsync(User);

            var order = new Order
            {
                ApplicationUserId = user?.Id,
                Total = 0,
                Status = "Pending",
                PaymentMethod = SelectedPaymentMethod
            };

            foreach (var it in items)
            {
                order.Items ??= new System.Collections.Generic.List<OrderItem>();
                order.Items.Add(new OrderItem
                {
                    ProductId = it.ProductId,
                    Quantity = it.Quantity,
                    UnitPrice = it.UnitPrice
                });
                order.Total += it.UnitPrice * it.Quantity;
            }

            // Handle payment methods
            if (SelectedPaymentMethod == PaymentMethod.CashOnDelivery)
            {
                order.PaymentReference = "COD";
                // Save order
                await _uow.Orders.AddAsync(order);
                await _uow.SaveAsync();
                // Save customer info
                if (!string.IsNullOrEmpty(user?.Id))
                {
                    var cust = new Customer
                    {
                        ApplicationUserId = user.Id,
                        Phone = Phone,
                        Address = Address
                    };
                    await _uow.Customers.AddAsync(cust);
                    await _uow.SaveAsync();
                }
                try
                {
                    if (!string.IsNullOrEmpty(user?.Email))
                    {
                        await _emailSender.SendEmailAsync(user.Email, "Order Confirmation", $"Your order #{order.Id} has been placed. Total: {order.Total:C}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send order confirmation email");
                }
                _cart.ClearCart();
                return RedirectToPage("/Index");
            }
            else if (SelectedPaymentMethod == PaymentMethod.bKash)
            {
                // Create bKash payment request
                var reference = await _bkash.CreatePaymentRequest(order.Total, System.Guid.NewGuid().ToString());
                order.PaymentReference = reference;
                await _uow.Orders.AddAsync(order);
                await _uow.SaveAsync();
                _cart.ClearCart();
                // In real app, redirect to bKash payment confirmation page
                return RedirectToPage("/Index");
            }

            // Default fallback
            await _uow.Orders.AddAsync(order);
            await _uow.SaveAsync();
            _cart.ClearCart();
            return RedirectToPage("/Index");
        }
    }
}
