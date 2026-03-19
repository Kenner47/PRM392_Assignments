package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.PaymentApi;
import com.example.prm.data.remote.dto.PaymentModels;
import com.example.prm.utils.ResultCallback;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class PaymentRepository {

    private final PaymentApi paymentApi = RetrofitClient.createService(PaymentApi.class);

    public void createMomoPayment(String orderId, double amount, ResultCallback<String> callback) {
        PaymentModels.CreateMomoRequest request = new PaymentModels.CreateMomoRequest(
                orderId,
                (long) amount,
                "Thanh toan don hang",
                ""
        );
        paymentApi.createMomoPayment(request).enqueue(new Callback<PaymentModels.MomoResponse>() {
            @Override
            public void onResponse(Call<PaymentModels.MomoResponse> call, Response<PaymentModels.MomoResponse> response) {
                if (response.isSuccessful() && response.body() != null) {
                    callback.onSuccess(response.body().payUrl != null ? response.body().payUrl : "");
                } else {
                    callback.onError("Create momo payment failed");
                }
            }

            @Override
            public void onFailure(Call<PaymentModels.MomoResponse> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Payment error");
            }
        });
    }
}
