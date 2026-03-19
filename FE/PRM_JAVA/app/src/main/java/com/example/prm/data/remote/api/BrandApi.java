package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.CatalogModels;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;

public interface BrandApi {

    @GET("Brand")
    Call<ApiResponse<CatalogModels.BrandResponse>> getAllBrands();

    @POST("Brand")
    Call<ApiResponse<CatalogModels.BrandDto>> createBrand(@Body CreateBrandRequest request);

    @PUT("Brand")
    Call<ApiResponse<CatalogModels.BrandDto>> updateBrand(@Body UpdateBrandRequest request);

    @DELETE("Brand/{id}")
    Call<ApiResponse<Boolean>> deleteBrand(@Path("id") String brandId);

    static String generateSlug(String name) {
        if (name == null) return "";
        return name.toLowerCase()
                .replaceAll("[àáạảãâầấậẩẫăằắặẳẵ]", "a")
                .replaceAll("[èéẹẻẽêềếệểễ]", "e")
                .replaceAll("[ìíịỉĩ]", "i")
                .replaceAll("[òóọỏõôồốộổỗơờớợởỡ]", "o")
                .replaceAll("[ùúụủũưừứựửữ]", "u")
                .replaceAll("[ỳýỵỷỹ]", "y")
                .replaceAll("đ", "d")
                .replaceAll("[^a-z0-9]", "-")
                .replaceAll("-+", "-")
                .replaceAll("^-|-$", "");
    }

    class CreateBrandRequest {
        public String brandName;
        public String slug;
        public String description;
        public String logoUrl;
        public String country;
        public boolean isActive;

        public CreateBrandRequest(String brandName, String description, String logoUrl, String country, boolean isActive) {
            this.brandName = brandName;
            this.slug = generateSlug(brandName);
            this.description = description;
            this.logoUrl = logoUrl;
            this.country = country;
            this.isActive = isActive;
        }
    }

    class UpdateBrandRequest {
        public String id;
        public String brandName;
        public String slug;
        public String description;
        public String logoUrl;
        public String country;
        public boolean isActive;

        public UpdateBrandRequest(String id, String brandName, String description, String logoUrl, String country, boolean isActive) {
            this.id = id;
            this.brandName = brandName;
            this.slug = generateSlug(brandName);
            this.description = description;
            this.logoUrl = logoUrl;
            this.country = country;
            this.isActive = isActive;
        }
    }
}
