using FurnitureStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FurnitureStore.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Автоматическое применение миграций при старте
            await context.Database.MigrateAsync();

            // Инициализация ролей
            string[] roles = { "Admin", "Manager", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Инициализация Администратора
            string adminEmail = "admin@shop.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "System Admin"
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Инициализация тестового каталога товаров
            if (!await context.Categories.AnyAsync())
            {
                var sofas = new Category { Name = "Диваны", ImageUrl = "/images/products/default-category.jpg" };
                var beds = new Category { Name = "Кровати", ImageUrl = "/images/products/default-category.jpg" };

                await context.Categories.AddRangeAsync(sofas, beds);
                await context.SaveChangesAsync();

                await context.Products.AddRangeAsync(
                    new Product
                    {
                        Name = "Угловой диван Loft",
                        Description = "Современный угловой диван в индустриальном стиле.",
                        Price = 45000,
                        DiscountPrice = 39990,
                        Material = "Ткань",
                        Color = "Серый",
                        Style = "Loft",
                        StockQuantity = 12,
                        CategoryId = sofas.Id
                    },
                    new Product
                    {
                        Name = "Кровать Scandinavia",
                        Description = "Двуспальная кровать из массива натурального дуба.",
                        Price = 32000,
                        DiscountPrice = null,
                        Material = "Дерево",
                        Color = "Белый",
                        Style = "Scandinavian",
                        StockQuantity = 5,
                        CategoryId = beds.Id
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}

//using FurnitureStore.Models;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;

//namespace FurnitureStore.Data
//{
//    public static class DbInitializer
//    {
//        public static async Task SeedAsync(IServiceProvider services)
//        {
//            var context = services.GetRequiredService<ApplicationDbContext>();
//            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
//            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

//            await context.Database.MigrateAsync();

//            string[] roles = { "Admin", "Manager", "Customer" };

//            foreach (var role in roles)
//            {
//                if (!await roleManager.RoleExistsAsync(role))
//                    await roleManager.CreateAsync(new IdentityRole(role));
//            }

//            var adminEmail = "admin@shop.com";
//            var adminUser = await userManager.FindByEmailAsync(adminEmail);

//            if (adminUser == null)
//            {
//                adminUser = new ApplicationUser
//                {
//                    UserName = adminEmail,
//                    Email = adminEmail,
//                    EmailConfirmed = true,
//                    FullName = "System Admin"
//                };

//                var result = await userManager.CreateAsync(adminUser, "Admin123!");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(adminUser, "Admin");
//                }
//            }

//            if (!context.Categories.Any())
//            {
//                var sofas = new Category { Name = "Диваны", ImageUrl = "/images/products/default-category.jpg" };
//                var beds = new Category { Name = "Кровати", ImageUrl = "/images/products/default-category.jpg" };
//                var tables = new Category { Name = "Столы", ImageUrl = "/images/products/default-category.jpg" };

//                context.Categories.AddRange(sofas, beds, tables);
//                await context.SaveChangesAsync();

//                context.Products.AddRange(
//                    new Product
//                    {
//                        Name = "Угловой диван Loft",
//                        Description = "Современный угловой диван в стиле loft.",
//                        Price = 45000,
//                        DiscountPrice = 39990,
//                        Material = "Ткань",
//                        Color = "Серый",
//                        Style = "Loft",
//                        Dimensions = "250x160x90",
//                        Weight = 75,
//                        StockQuantity = 10,
//                        CategoryId = sofas.Id,
//                        Images = new List<ProductImage>
//                        {
//                            new ProductImage { ImageUrl = "/images/products/default-product.jpg", IsMain = true }
//                        }
//                    },
//                    new Product
//                    {
//                        Name = "Кровать Scandinavia",
//                        Description = "Двуспальная кровать из массива дерева.",
//                        Price = 32000,
//                        Material = "Дерево",
//                        Color = "Белый",
//                        Style = "Scandinavian",
//                        Dimensions = "200x160x100",
//                        Weight = 60,
//                        StockQuantity = 5,
//                        CategoryId = beds.Id,
//                        Images = new List<ProductImage>
//                        {
//                            new ProductImage { ImageUrl = "/images/products/default-product.jpg", IsMain = true }
//                        }
//                    }
//                );

//                await context.SaveChangesAsync();
//            }
//        }
//    }
//}
