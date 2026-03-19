package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.ProductModels;

import java.util.List;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;
import retrofit2.http.Query;

public interface ProductApi {

    @GET("Product")
    Call<ApiResponse<ProductModels.ProductListResponse>> getProducts(
            @Query("page") int page,
            @Query("pageSize") int pageSize,
            @Query("search") String search,
            @Query("categoryId") String categoryId,
            @Query("brandId") String brandId,
            @Query("sortBy") String sortBy,
            @Query("isAscending") boolean isAscending
    );

    @GET("Product/{id}")
    Call<ApiResponse<ProductModels.ProductResp>> getProductById(@Path("id") String productId);

    @POST("Product")
    Call<ApiResponse<ProductModels.ProductResp>> createProduct(@Body CreateProductRequest request);

    @PUT("Product")
    Call<ApiResponse<ProductModels.ProductResp>> updateProduct(@Body UpdateProductRequest request);

    @DELETE("Product/{id}")
    Call<ApiResponse<Boolean>> deleteProduct(@Path("id") String productId);

    @POST("Product/{productId}/variant")
    Call<ApiResponse<ProductModels.ProductVariantResp>> addProductVariant(
            @Path("productId") String productId,
            @Body CreateProductVariantRequest request
    );

    @PUT("Product/variant")
    Call<ApiResponse<ProductModels.ProductVariantResp>> updateProductVariant(
            @Body UpdateProductVariantRequest request
    );

    class CreateProductRequest {
        public final String categoryId;
        public final String brandId;
        public final String productName;
        public final String slug;
        public final String description;
        public final double basePrice;
        public final boolean isActive;
        public final List<CreateProductVariantRequest> variants;
        public final List<String> imageUrls;

        public CreateProductRequest(String categoryId, String brandId, String productName, String slug,
                                    String description, double basePrice, boolean isActive,
                                    List<CreateProductVariantRequest> variants, List<String> imageUrls) {
            this.categoryId = categoryId;
            this.brandId = brandId;
            this.productName = productName;
            this.slug = slug;
            this.description = description;
            this.basePrice = basePrice;
            this.isActive = isActive;
            this.variants = variants;
            this.imageUrls = imageUrls;
        }
    }

    class UpdateProductRequest {
        public final String id;
        public final String categoryId;
        public final String brandId;
        public final String productName;
        public final String slug;
        public final String description;
        public final double basePrice;
        public final boolean isActive;
        public final List<String> imageUrls;

        public UpdateProductRequest(String id, String categoryId, String brandId, String productName, String slug,
                                    String description, double basePrice, boolean isActive, List<String> imageUrls) {
            this.id = id;
            this.categoryId = categoryId;
            this.brandId = brandId;
            this.productName = productName;
            this.slug = slug;
            this.description = description;
            this.basePrice = basePrice;
            this.isActive = isActive;
            this.imageUrls = imageUrls;
        }
    }

    class CreateProductVariantRequest {
        public final String sku;
        public final String size;
        public final String color;
        public final String weight;
        public final String gripSize;
        public final String stringTension;
        public final String speed;
        public final String material;
        public final double priceAdjustment;
        public final int stockQuantity;
        public final boolean isActive;

        public CreateProductVariantRequest(String sku, String size, String color, String weight,
                                           String gripSize, String stringTension, String speed,
                                           String material, double priceAdjustment, int stockQuantity, boolean isActive) {
            this.sku = sku;
            this.size = size;
            this.color = color;
            this.weight = weight;
            this.gripSize = gripSize;
            this.stringTension = stringTension;
            this.speed = speed;
            this.material = material;
            this.priceAdjustment = priceAdjustment;
            this.stockQuantity = stockQuantity;
            this.isActive = isActive;
        }
    }

    class UpdateProductVariantRequest {
        public final String id;
        public final String size;
        public final String color;
        public final double priceAdjustment;
        public final int stockQuantity;
        public final boolean isActive;

        public UpdateProductVariantRequest(String id, String size, String color, double priceAdjustment,
                                           int stockQuantity, boolean isActive) {
            this.id = id;
            this.size = size;
            this.color = color;
            this.priceAdjustment = priceAdjustment;
            this.stockQuantity = stockQuantity;
            this.isActive = isActive;
        }
    }
}
