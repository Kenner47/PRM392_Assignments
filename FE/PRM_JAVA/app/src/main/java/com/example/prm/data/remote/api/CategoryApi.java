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

public interface CategoryApi {

    @GET("Category")
    Call<ApiResponse<CatalogModels.CategoryResponse>> getAllCategories();

    @POST("Category")
    Call<ApiResponse<CatalogModels.CategoryDto>> createCategory(@Body CreateCategoryRequest request);

    @PUT("Category")
    Call<ApiResponse<CatalogModels.CategoryDto>> updateCategory(@Body UpdateCategoryRequest request);

    @DELETE("Category/{id}")
    Call<ApiResponse<Boolean>> deleteCategory(@Path("id") String categoryId);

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

    class CreateCategoryRequest {
        public final String categoryName;
        public final String description;
        public final String slug;
        public final String imageUrl;

        public CreateCategoryRequest(String categoryName, String description) {
            this.categoryName = categoryName;
            this.description = description;
            this.slug = generateSlug(categoryName);
            // Using a placeholder URL instead of empty string as it might cause validation errors
            this.imageUrl = "https://placehold.co/600x400?text=Category";
        }
    }

    class UpdateCategoryRequest {
        public final String id;
        public final String categoryName;
        public final String description;
        public final String slug;
        public final String imageUrl;

        public UpdateCategoryRequest(String id, String categoryName, String description) {
            this.id = id;
            this.categoryName = categoryName;
            this.description = description;
            this.slug = generateSlug(categoryName);
            this.imageUrl = "https://placehold.co/600x400?text=Category";
        }
    }
}
