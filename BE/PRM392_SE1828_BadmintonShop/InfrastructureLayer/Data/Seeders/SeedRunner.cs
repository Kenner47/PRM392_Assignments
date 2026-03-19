using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Data.Seeders;

public static class SeedRunner
{
    public static void ApplyAll(ModelBuilder modelBuilder)
    {
        // independent first
        BrandSeed.Apply(modelBuilder);
        CategorySeed.Apply(modelBuilder);
        VoucherSeed.Apply(modelBuilder);
        UserSeed.Apply(modelBuilder);

        // depends on User
        AddressSeed.Apply(modelBuilder);
        CartSeed.Apply(modelBuilder);

        // depends on Brand + Category
        ProductSeed.Apply(modelBuilder);
        ProductVariantSeed.Apply(modelBuilder);
        ProductImageSeed.Apply(modelBuilder);

        // depends on Cart + Variant
        CartItemSeed.Apply(modelBuilder);

        // orders flow
        OrderSeed.Apply(modelBuilder);
        OrderDetailSeed.Apply(modelBuilder);
        PaymentSeed.Apply(modelBuilder);
        ReviewSeed.Apply(modelBuilder);
    }
}
