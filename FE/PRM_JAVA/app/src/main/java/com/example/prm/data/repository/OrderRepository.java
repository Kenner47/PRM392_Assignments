package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.OrderApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.OrderModels;
import com.example.prm.utils.ResultCallback;

import java.util.Collections;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class OrderRepository {

    private final OrderApi orderApi = RetrofitClient.createService(OrderApi.class);

    public void createOrder(OrderModels.CreateOrderRequest request, ResultCallback<OrderModels.OrderResponse> callback) {
        orderApi.createOrder(request).enqueue(new Callback<ApiResponse<OrderModels.OrderResponse>>() {
            @Override
            public void onResponse(Call<ApiResponse<OrderModels.OrderResponse>> call,
                                   Response<ApiResponse<OrderModels.OrderResponse>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Create order failed"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<OrderModels.OrderResponse>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Unknown error");
            }
        });
    }

    public void getOrders(ResultCallback<java.util.List<OrderModels.OrderResponse>> callback) {
        orderApi.getOrders(1, 10).enqueue(new Callback<OrderModels.OrderListResponse>() {
            @Override
            public void onResponse(Call<OrderModels.OrderListResponse> call,
                                   Response<OrderModels.OrderListResponse> response) {
                if (response.isSuccessful() && response.body() != null && response.body().data != null) {
                    callback.onSuccess(response.body().data.orders != null
                            ? response.body().data.orders : Collections.emptyList());
                } else {
                    callback.onError("Failed to load orders");
                }
            }

            @Override
            public void onFailure(Call<OrderModels.OrderListResponse> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Failed to load orders");
            }
        });
    }
}
