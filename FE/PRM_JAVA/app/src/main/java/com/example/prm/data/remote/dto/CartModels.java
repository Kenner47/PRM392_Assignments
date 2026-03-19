package com.example.prm.data.remote.dto;

import com.google.gson.annotations.SerializedName;

import java.util.List;

public final class CartModels {

    private CartModels() {
    }

    public static class CartDataDto {
        @SerializedName("id")
        public String id;
        @SerializedName("userId")
        public String userId;
        @SerializedName("items")
        public List<CartItemDto> items;
        @SerializedName("subtotal")
        public double subtotal;
        @SerializedName("totalItems")
        public int totalItems;
    }

    public static class CartItemDto {
        @SerializedName("id")
        public String id;
        @SerializedName("productVariantId")
        public String productVariantId;
        @SerializedName("productId")
        public String productId;
        @SerializedName("productName")
        public String productName;
        @SerializedName("brandName")
        public String brandName;
        @SerializedName("size")
        public String size;
        @SerializedName("color")
        public String color;
        @SerializedName("sku")
        public String sku;
        @SerializedName("imageUrl")
        public String imageUrl;
        @SerializedName("unitPrice")
        public double unitPrice;
        @SerializedName("quantity")
        public int quantity;
        @SerializedName("subtotal")
        public double subtotal;
        @SerializedName("stockQuantity")
        public int stockQuantity;
        @SerializedName("isAvailable")
        public boolean isAvailable;
    }

    public static class UpdateCartRequest {
        public final String cartItemId;
        public final int quantity;

        public UpdateCartRequest(String cartItemId, int quantity) {
            this.cartItemId = cartItemId;
            this.quantity = quantity;
        }
    }
}
