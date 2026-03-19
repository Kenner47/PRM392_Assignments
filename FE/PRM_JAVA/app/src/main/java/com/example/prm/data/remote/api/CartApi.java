package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.CartModels;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;

public interface CartApi {

    @GET("Cart")
    Call<ApiResponse<CartModels.CartDataDto>> getCart();

    @POST("Cart/add")
    Call<ApiResponse<CartModels.CartDataDto>> addToCart(@Body AddToCartRequest request);

    @PUT("Cart/update")
    Call<ApiResponse<CartModels.CartDataDto>> updateCart(@Body CartModels.UpdateCartRequest request);

    @DELETE("Cart/remove/{cartItemId}")
    Call<ApiResponse<Boolean>> removeFromCart(@Path("cartItemId") String cartItemId);

    @DELETE("Cart/clear")
    Call<ApiResponse<Boolean>> clearCart();

    class AddToCartRequest {
        public final String productVariantId;
        public final int quantity;

        public AddToCartRequest(String productVariantId, int quantity) {
            this.productVariantId = productVariantId;
            this.quantity = quantity;
        }
    }
}
