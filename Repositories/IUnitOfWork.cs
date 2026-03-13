using Richfood.Models;
using System;
using System.Threading.Tasks;

namespace Richfood.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        // Expose underlying context for queries that require Include
        Richfood.Data.ApplicationDbContext Context { get; }
        IGenericRepository<Product> Products { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Order> Orders { get; }
        IGenericRepository<OrderItem> OrderItems { get; }
        IGenericRepository<Customer> Customers { get; }

        Task<int> SaveAsync();
    }
}
