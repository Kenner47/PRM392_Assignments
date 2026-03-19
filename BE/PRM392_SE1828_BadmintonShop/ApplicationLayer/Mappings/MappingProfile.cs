using ApplicationLayer.DTOs.Request.Accounts;
using ApplicationLayer.DTOs.Request.Addresses;
using ApplicationLayer.DTOs.Request.Auths;
using ApplicationLayer.DTOs.Request.Brands;
using ApplicationLayer.DTOs.Request.Categories;
using ApplicationLayer.DTOs.Request.Products;
using ApplicationLayer.DTOs.Request.Reviews;
using ApplicationLayer.DTOs.Request.Vouchers;
using ApplicationLayer.DTOs.Response.Accounts;
using ApplicationLayer.DTOs.Response.Addresses;
using ApplicationLayer.DTOs.Response.Auths;
using ApplicationLayer.DTOs.Response.Brands;
using ApplicationLayer.DTOs.Response.Categories;
using ApplicationLayer.DTOs.Response.Products;
using ApplicationLayer.DTOs.Response.Reviews;
using ApplicationLayer.DTOs.Response.Vouchers;
using AutoMapper;
using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User & Auth Mappings
            CreateMap<User, UserInfoResp>()
                .ForMember(dest => dest.RoleDisplay, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.StatusDisplay, opt => opt.MapFrom(src => src.Status.ToString()));
            
            CreateMap<User, UserProfileResp>()
                .ForMember(dest => dest.RoleDisplay, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.StatusDisplay, opt => opt.MapFrom(src => src.Status.ToString()));
            
            CreateMap<RegisterReq, User>()
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.AuthProvider, opt => opt.Ignore());
            
            CreateMap<UpdateProfileReq, User>();

            // Category Mappings
            CreateMap<Category, CategoryResp>();
            CreateMap<CreateCategoryReq, Category>();
            CreateMap<UpdateCategoryReq, Category>();

            // Brand Mappings
            CreateMap<Brand, BrandResp>();
            CreateMap<CreateBrandReq, Brand>();
            CreateMap<UpdateBrandReq, Brand>();

            // Address Mappings
            CreateMap<Address, AddressResp>()
                .ForMember(dest => dest.FullAddress, opt => opt.MapFrom(src => 
                    $"{src.DetailAddress}, {src.Ward}, {src.District}, {src.Province}"));
            CreateMap<CreateAddressReq, Address>();
            CreateMap<UpdateAddressReq, Address>();

            // Product Mappings
            CreateMap<Product, ProductResp>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.BrandName))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ProductImages))
                .ForMember(dest => dest.Variants, opt => opt.MapFrom(src => src.ProductVariants));
            
            // ProductDetailResp mapping
            CreateMap<Product, ProductDetailResp>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.BrandName))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ProductImages))
                .ForMember(dest => dest.Variants, opt => opt.MapFrom(src => src.ProductVariants))
                .ForMember(dest => dest.AverageRating, opt => opt.Ignore())
                .ForMember(dest => dest.TotalReviews, opt => opt.Ignore());
            
            CreateMap<ProductImage, ProductImageResp>();
            
            CreateMap<ProductVariant, ProductVariantResp>()
                .ForMember(dest => dest.FinalPrice, opt => opt.MapFrom(src => 
                    src.Product.BasePrice + src.PriceAdjustment));

            CreateMap<CreateProductReq, Product>();
            CreateMap<UpdateProductReq, Product>();
            CreateMap<CreateProductVariantReq, ProductVariant>();
            CreateMap<UpdateProductVariantReq, ProductVariant>();

            // Review Mappings
            CreateMap<Review, ReviewResp>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.UserAvatar, opt => opt.MapFrom(src => src.User.AvatarUrl));
            CreateMap<CreateReviewReq, Review>();
            CreateMap<UpdateReviewReq, Review>();

            // Voucher Mappings
            CreateMap<Voucher, VoucherResp>()
                .ForMember(dest => dest.IsValid, opt => opt.MapFrom(src => 
                    src.IsActive && src.StartDate <= DateTime.UtcNow && src.EndDate >= DateTime.UtcNow && src.UsedCount < src.UsageLimit));
            CreateMap<CreateVoucherReq, Voucher>();
            CreateMap<UpdateVoucherReq, Voucher>();
        }
    }
}
