package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.OrderModels;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Path;
import retrofit2.http.Query;

public interface OrderApi {

    @POST("Order")
    Call<ApiResponse<OrderModels.OrderResponse>> createOrder(@Body OrderModels.CreateOrderRequest request);

    @GET("order")
    Call<OrderModels.OrderListResponse> getOrders(@Query("page") int page, @Query("pageSize") int pageSize);

    @GET("order/{id}")
    Call<OrderModels.OrderResponse> getOrderDetail(@Path("id") String orderId);
}
