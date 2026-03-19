package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.CartApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.CartModels;
import com.example.prm.utils.ResultCallback;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class CartRepository {

    private final CartApi cartApi = RetrofitClient.createService(CartApi.class);

    public void getCart(ResultCallback<CartModels.CartDataDto> callback) {
        cartApi.getCart().enqueue(new Callback<ApiResponse<CartModels.CartDataDto>>() {
            @Override
            public void onResponse(Call<ApiResponse<CartModels.CartDataDto>> call,
                                   Response<ApiResponse<CartModels.CartDataDto>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to get cart"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<CartModels.CartDataDto>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
            }
        });
    }

    public void addToCart(String productVariantId, int quantity, ResultCallback<String> callback) {
        cartApi.addToCart(new CartApi.AddToCartRequest(productVariantId, quantity))
                .enqueue(new Callback<ApiResponse<CartModels.CartDataDto>>() {
                    @Override
                    public void onResponse(Call<ApiResponse<CartModels.CartDataDto>> call,
                                           Response<ApiResponse<CartModels.CartDataDto>> response) {
                        if (response.isSuccessful() && response.body() != null && response.body().isSuccess()) {
                            callback.onSuccess(response.body().getMessage() != null
                                    ? response.body().getMessage() : "Added to cart");
                        } else {
                            callback.onError(RepositoryHelper.parseError(response, "Failed to add to cart"));
                        }
                    }

                    @Override
                    public void onFailure(Call<ApiResponse<CartModels.CartDataDto>> call, Throwable throwable) {
                        callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
                    }
                });
    }

    public void updateCartItem(String cartItemId, int quantity, ResultCallback<String> callback) {
        cartApi.updateCart(new CartModels.UpdateCartRequest(cartItemId, quantity))
                .enqueue(new MessageCallback<>("Failed to update cart", callback));
    }

    public void removeFromCart(String cartItemId, ResultCallback<String> callback) {
        cartApi.removeFromCart(cartItemId).enqueue(new MessageCallback<>("Failed to remove cart item", callback));
    }

    public void clearCart(ResultCallback<String> callback) {
        cartApi.clearCart().enqueue(new MessageCallback<>("Failed to clear cart", callback));
    }

    private static class MessageCallback<T> implements Callback<ApiResponse<T>> {
        private final String fallbackMessage;
        private final ResultCallback<String> callback;

        private MessageCallback(String fallbackMessage, ResultCallback<String> callback) {
            this.fallbackMessage = fallbackMessage;
            this.callback = callback;
        }

        @Override
        public void onResponse(Call<ApiResponse<T>> call, Response<ApiResponse<T>> response) {
            if (response.isSuccessful() && response.body() != null && response.body().isSuccess()) {
                callback.onSuccess(response.body().getMessage() != null ? response.body().getMessage() : "Success");
            } else {
                callback.onError(RepositoryHelper.parseError(response, fallbackMessage));
            }
        }

        @Override
        public void onFailure(Call<ApiResponse<T>> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
        }
    }
}
