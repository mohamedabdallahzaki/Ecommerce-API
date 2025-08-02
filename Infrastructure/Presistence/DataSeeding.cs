using DomainLayer.Contracts;
using DomainLayer.Models;
using DomainLayer.Models.IdentityModule;
using DomainLayer.Models.OrderModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Data;
using Presistence.IdentityStoredDbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence
{
    public class DataSeeding(StoreDbContext _dbContext,StoredIdentityDbContext identityDbContext ,UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> role) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            try
            {

                var PendingMigation = await _dbContext.Database.GetPendingMigrationsAsync();
                if (PendingMigation.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                if (!_dbContext.Set<ProductBrand>().Any())
                {
                 
                    var productBrandData = File.OpenRead(@"..\Infrastructure\Presistence\Dataseed\brands.json");
                    var productBrand = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrandData);
                    if (productBrand is not null && productBrand.Any())
                    {
                       await _dbContext.ProductBrands.AddRangeAsync(productBrand);
                        
                    }
                }

                if (!_dbContext.Set<ProductType>().Any())
                {
                    

                    var productTypeData = File.OpenRead(@"..\Infrastructure\Presistence\Dataseed\types.json");
                    var productType = await JsonSerializer.DeserializeAsync<List<ProductType>>(productTypeData);
                    if (productType is not null && productType.Any())
                    {
                      await  _dbContext.ProductTypes.AddRangeAsync(productType);
                        
                    }
                }

                if (!_dbContext.Set<Product>().Any())
                {
         

                    var productData = File.OpenRead(@"..\Infrastructure\Presistence\Dataseed\products.json");
                    var product = await JsonSerializer.DeserializeAsync<List<Product>>(productData);
                    if (product is not null && product.Any())
                    {
                      await  _dbContext.Products.AddRangeAsync(product);
                    }
                }
                if (!_dbContext.Set<DeliveryMethod>().Any())
                {


                    var productData = File.OpenRead(@"..\Infrastructure\Presistence\Dataseed\delivery.json");
                    var deliveryMethods = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(productData);
                    if (deliveryMethods is not null && deliveryMethods.Any())
                    {
                        await _dbContext.Set<DeliveryMethod>().AddRangeAsync(deliveryMethods);
                    }
                }
                await  _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            { }
        }

        public async Task IdentityDataSeedAsync()
        {
            try
            {

                if (role.Roles.Any())
                {
                    await role.CreateAsync(new IdentityRole("Admin"));
                    await role.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (userManager.Users.Any())
                {
                    ApplicationUser user01 = new ApplicationUser()
                    {
                        DisplayName = "Mohamed Abdallah",
                        Email = "Mohamed@Gmail.com",
                        PhoneNumber = "01022222222",
                        UserName = "Mohamed123"
                    };
                    ApplicationUser user02 = new ApplicationUser()
                    {
                        DisplayName = "Ali Abdallah",
                        Email = "Ali@Gmail.com",
                        PhoneNumber = "01022222222",
                        UserName = "Ali"
                    };

                    await userManager.CreateAsync(user01, "P@ssw0rd");
                    await userManager.CreateAsync(user02, "P@ssw0rd");

                    await userManager.AddToRoleAsync(user01, "SuperAdmin");
                    await userManager.AddToRoleAsync(user02, "Admin");
                }

                await identityDbContext.SaveChangesAsync();

            }
            catch
            {

            }
        }
    }
}
