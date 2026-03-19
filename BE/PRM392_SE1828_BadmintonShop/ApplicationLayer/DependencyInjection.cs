using ApplicationLayer.Services.Accounts;
using ApplicationLayer.Services.Addresses;
using ApplicationLayer.Services.Auths;
using ApplicationLayer.Services.Brand;
using ApplicationLayer.Services.Carts;
using ApplicationLayer.Services.Categories;
using ApplicationLayer.Services.Orders;
using ApplicationLayer.Services.Products;
using ApplicationLayer.Services.Reviews;
using ApplicationLayer.Services.StockImports;
using ApplicationLayer.Services.Vouchers;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicationLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register AutoMapper
            services.AddAutoMapper(typeof(DependencyInjection).Assembly);

            // Register All Implemented Services
            services.AddScoped<IGoogleAuthService, GoogleAuthService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IVoucherSerice, VoucherService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IStockImportService, StockImportService>();

            return services;
        }
    }
}
