using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Richfood.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Richfood.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            string[] roles = new[] { "Admin", "Customer" };
            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                {
                    await roleManager.CreateAsync(new IdentityRole(r));
                }
            }

            var adminEmail = "admin@richfood.local";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "Admin" };
                await userManager.CreateAsync(admin, "P@ssword1!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (!context.Categories.Any())
            {
                context.Categories.Add(new Category { Name = "Beverages", Description = "Drinks" });
                context.Categories.Add(new Category { Name = "Snacks", Description = "Tasty snacks" });
                context.Categories.Add(new Category { Name = "Main Course", Description = "Hearty main dishes" });
                context.Categories.Add(new Category { Name = "Poultry", Description = "Chicken and other poultry" });
                context.Categories.Add(new Category { Name = "Desserts", Description = "Sweets and desserts" });
                await context.SaveChangesAsync();
            }

            if (!context.Products.Any())
            {
                var beverages = context.Categories.First(c => c.Name == "Beverages");
                var main = context.Categories.First(c => c.Name == "Main Course");
                var poultry = context.Categories.First(c => c.Name == "Poultry");
                var desserts = context.Categories.First(c => c.Name == "Desserts");

                context.Products.Add(new Product
                {
                    Name = "Sample Tea",
                    Description = "Fresh brewed green tea, served hot.",
                    Price = 2.5M,
                    CategoryId = beverages.Id,
                    ImageUrl = "/images/sample-tea.jpg",
                    IsAvailable = true
                });

                context.Products.Add(new Product
                {
                    Name = "Beef Curry",
                    Description = "Rich, spicy beef curry cooked slowly with traditional spices.",
                    Price = 8.99M,
                    CategoryId = main.Id,
                    ImageUrl = "/images/beef-curry.jpg",
                    IsAvailable = true
                });

                context.Products.Add(new Product
                {
                    Name = "Black Chicken (Kalo Murgi)",
                    Description = "A unique poultry dish with deep flavors, special to local cuisine.",
                    Price = 10.50M,
                    CategoryId = poultry.Id,
                    ImageUrl = "/images/black-chicken.jpg",
                    IsAvailable = true
                });

                context.Products.Add(new Product
                {
                    Name = "Chocolate Delight",
                    Description = "Decadent chocolate dessert, perfect finish for a meal.",
                    Price = 4.75M,
                    CategoryId = desserts.Id,
                    ImageUrl = "/images/chocolate-delight.jpg",
                    IsAvailable = true
                });

                await context.SaveChangesAsync();
            }
        }
    }
}
