package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.VoucherApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.VoucherModels;
import com.example.prm.utils.ResultCallback;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class VoucherRepository {

    private final VoucherApi voucherApi = RetrofitClient.createService(VoucherApi.class);

    public void getAllVouchers(ResultCallback<VoucherModels.VoucherListResp> callback) {
        voucherApi.getAllVouchers(1, 100).enqueue(new Callback<ApiResponse<VoucherModels.VoucherListResp>>() {
            @Override
            public void onResponse(Call<ApiResponse<VoucherModels.VoucherListResp>> call,
                                   Response<ApiResponse<VoucherModels.VoucherListResp>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to fetch vouchers"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<VoucherModels.VoucherListResp>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Connection error");
            }
        });
    }

    public void getVoucherById(String id, ResultCallback<VoucherModels.VoucherResp> callback) {
        voucherApi.getVoucherById(id).enqueue(new VoucherItemCallback(callback, "Failed to fetch voucher details"));
    }

    public void createVoucher(VoucherModels.CreateVoucherReq request, ResultCallback<VoucherModels.VoucherResp> callback) {
        voucherApi.createVoucher(request).enqueue(new VoucherItemCallback(callback, "Failed to create voucher"));
    }

    public void updateVoucher(VoucherModels.UpdateVoucherReq request, ResultCallback<VoucherModels.VoucherResp> callback) {
        voucherApi.updateVoucher(request).enqueue(new VoucherItemCallback(callback, "Failed to update voucher"));
    }

    public void deleteVoucher(String id, ResultCallback<Boolean> callback) {
        voucherApi.deleteVoucher(id).enqueue(new Callback<ApiResponse<Boolean>>() {
            @Override
            public void onResponse(Call<ApiResponse<Boolean>> call, Response<ApiResponse<Boolean>> response) {
                if (response.isSuccessful() && response.body() != null && response.body().isSuccess()) {
                    callback.onSuccess(Boolean.TRUE);
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to delete voucher"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<Boolean>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Connection error");
            }
        });
    }

    private static class VoucherItemCallback implements Callback<ApiResponse<VoucherModels.VoucherResp>> {
        private final ResultCallback<VoucherModels.VoucherResp> callback;
        private final String fallbackMessage;

        private VoucherItemCallback(ResultCallback<VoucherModels.VoucherResp> callback, String fallbackMessage) {
            this.callback = callback;
            this.fallbackMessage = fallbackMessage;
        }

        @Override
        public void onResponse(Call<ApiResponse<VoucherModels.VoucherResp>> call,
                               Response<ApiResponse<VoucherModels.VoucherResp>> response) {
            if (response.isSuccessful() && response.body() != null &&
                    response.body().isSuccess() && response.body().getData() != null) {
                callback.onSuccess(response.body().getData());
            } else {
                callback.onError(RepositoryHelper.parseError(response, fallbackMessage));
            }
        }

        @Override
        public void onFailure(Call<ApiResponse<VoucherModels.VoucherResp>> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Connection error");
        }
    }
}
