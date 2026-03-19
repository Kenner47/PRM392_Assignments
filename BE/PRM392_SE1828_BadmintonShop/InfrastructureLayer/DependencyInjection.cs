using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using InfrastructureLayer.Core;
using InfrastructureLayer.Core.JWT;
using InfrastructureLayer.Core.Payments;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static Org.BouncyCastle.Math.EC.ECCurve;
using ApplicationLayer.Services.Payments;
using InfrastructureLayer.Core.Payments;

namespace InfrastructureLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Add DbContext
            services.AddDbContext<BadmintonDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(BadmintonDbContext).Assembly.FullName)
                )
            );

            // Register Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartItemRepository, CartItemRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<IVoucherRepository, VoucherRepository>();

            // Stock Import Repositories
            services.AddScoped<IStockImportRepository, StockImportRepository>();
            services.AddScoped<IStockImportDetailRepository, StockImportDetailRepository>();
            services.AddScoped<IStockHistoryRepository, StockHistoryRepository>();

            // Register Services - All interfaces from DomainLayer.InterfaceJWT
            services.AddScoped<IJWTService, JWTService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();

            // Add HttpContextAccessor
            services.AddHttpContextAccessor();

            // ===== MoMo Payment Config =====
            services.Configure<MomoOptions>(configuration.GetSection("MomoAPI"));
            services.AddHttpClient<IMomoPaymentService, MomoPaymentService>();

            return services;
        }
    }
}
