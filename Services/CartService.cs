using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Richfood.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Richfood.Services
{
    public class CartService
    {
        private const string SessionKey = "Cart.Session";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext.Session;

        public List<CartItem> GetCart()
        {
            var json = Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(json)) return new List<CartItem>();
            return JsonConvert.DeserializeObject<List<CartItem>>(json);
        }

        public void SaveCart(List<CartItem> items)
        {
            var json = JsonConvert.SerializeObject(items);
            Session.SetString(SessionKey, json);
        }

        public void AddToCart(Product product, int quantity = 1)
        {
            var items = GetCart();
            var existing = items.FirstOrDefault(i => i.ProductId == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }

            SaveCart(items);
        }

        public void RemoveFromCart(int productId)
        {
            var items = GetCart();
            var existing = items.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null)
            {
                items.Remove(existing);
                SaveCart(items);
            }
        }

        public void ClearCart()
        {
            SaveCart(new List<CartItem>());
        }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
    }
}
