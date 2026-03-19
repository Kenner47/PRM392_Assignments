package com.example.prm.data.remote.dto;

import com.google.gson.annotations.SerializedName;

import java.util.List;

public final class ProductModels {

    private ProductModels() {
    }

    public static class ProductListResponse {
        @SerializedName("products")
        public List<ProductResp> products;

        @SerializedName("pagination")
        public PaginationResp pagination;
    }

    public static class ProductResp {
        @SerializedName("id")
        public String id;
        @SerializedName("categoryId")
        public String categoryId;
        @SerializedName("categoryName")
        public String categoryName;
        @SerializedName("brandId")
        public String brandId;
        @SerializedName("brandName")
        public String brandName;
        @SerializedName("productName")
        public String productName;
        @SerializedName("slug")
        public String slug;
        @SerializedName("description")
        public String description;
        @SerializedName("basePrice")
        public double basePrice;
        @SerializedName("isActive")
        public boolean isActive;
        @SerializedName("images")
        public List<ProductImageResp> images;
        @SerializedName("variants")
        public List<ProductVariantResp> variants;
        @SerializedName("createdAt")
        public String createdAt;
    }

    public static class ProductImageResp {
        @SerializedName("id")
        public String id;
        @SerializedName("imageUrl")
        public String imageUrl;
        @SerializedName("altText")
        public String altText;
        @SerializedName("displayOrder")
        public int displayOrder;
        @SerializedName("isPrimary")
        public boolean isPrimary;
    }

    public static class ProductVariantResp {
        @SerializedName("id")
        public String id;
        @SerializedName("productId")
        public String productId;
        @SerializedName("sku")
        public String sku;
        @SerializedName("size")
        public String size;
        @SerializedName("color")
        public String color;
        @SerializedName("weight")
        public String weight;
        @SerializedName("gripSize")
        public String gripSize;
        @SerializedName("stringTension")
        public String stringTension;
        @SerializedName("speed")
        public String speed;
        @SerializedName("material")
        public String material;
        @SerializedName("priceAdjustment")
        public double priceAdjustment;
        @SerializedName("finalPrice")
        public double finalPrice;
        @SerializedName("stockQuantity")
        public int stockQuantity;
        @SerializedName("isActive")
        public boolean isActive;
    }

    public static class PaginationResp {
        @SerializedName("currentPage")
        public int currentPage;
        @SerializedName("pageSize")
        public int pageSize;
        @SerializedName("totalPages")
        public int totalPages;
        @SerializedName("totalItems")
        public int totalItems;
    }
}
