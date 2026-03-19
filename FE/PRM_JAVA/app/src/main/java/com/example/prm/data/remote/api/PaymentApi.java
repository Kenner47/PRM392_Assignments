package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.PaymentModels;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.POST;

public interface PaymentApi {

    @POST("payments/momo/create")
    Call<PaymentModels.MomoResponse> createMomoPayment(@Body PaymentModels.CreateMomoRequest request);
}
