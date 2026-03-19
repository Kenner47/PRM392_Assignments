package com.example.prm.data.remote.dto;

import com.google.gson.annotations.SerializedName;

import java.util.List;

public final class CatalogModels {

    private CatalogModels() {
    }

    public static class CategoryResponse {
        @SerializedName("categories")
        public List<CategoryDto> categories;
    }

    public static class CategoryDto {
        @SerializedName("id")
        public String id;
        @SerializedName("categoryName")
        public String name;
        @SerializedName("slug")
        public String slug;
        @SerializedName("description")
        public String description;
        @SerializedName("imageUrl")
        public String imageUrl;
    }

    public static class BrandResponse {
        @SerializedName("brands")
        public List<BrandDto> brands;
    }

    public static class BrandDto {
        @SerializedName("id")
        public String id;
        @SerializedName("brandName")
        public String name;
        @SerializedName("slug")
        public String slug;
        @SerializedName("description")
        public String description;
        @SerializedName("logoUrl")
        public String logoUrl;
        @SerializedName("country")
        public String country;
        @SerializedName("isActive")
        public boolean isActive;
    }
}
