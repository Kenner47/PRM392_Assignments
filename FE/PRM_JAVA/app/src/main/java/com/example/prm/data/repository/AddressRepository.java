package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.AddressApi;
import com.example.prm.data.remote.dto.AddressModels;
import com.example.prm.utils.ResultCallback;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class AddressRepository {

    private final AddressApi addressApi = RetrofitClient.createService(AddressApi.class);

    public void getAddresses(ResultCallback<java.util.List<AddressModels.AddressResponse>> callback) {
        addressApi.getAddresses().enqueue(new Callback<AddressModels.AddressListResponse>() {
            @Override
            public void onResponse(Call<AddressModels.AddressListResponse> call,
                                   Response<AddressModels.AddressListResponse> response) {
                if (response.isSuccessful() && response.body() != null) {
                    callback.onSuccess(response.body().data != null ? response.body().data : java.util.Collections.emptyList());
                } else {
                    callback.onError("Cannot load addresses");
                }
            }

            @Override
            public void onFailure(Call<AddressModels.AddressListResponse> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Unknown error");
            }
        });
    }

    public void createAddress(AddressModels.CreateAddressRequest request, ResultCallback<Void> callback) {
        addressApi.createAddress(request).enqueue(new VoidCallback("Create address failed", callback));
    }

    public void updateAddress(AddressModels.CreateAddressRequest request, ResultCallback<Void> callback) {
        addressApi.updateAddress(request).enqueue(new VoidCallback("Update address failed", callback));
    }

    public void setDefaultAddress(String id, ResultCallback<Void> callback) {
        addressApi.setDefaultAddress(id).enqueue(new VoidCallback("Set default address failed", callback));
    }

    public void deleteAddress(String id, ResultCallback<Void> callback) {
        addressApi.deleteAddress(id).enqueue(new VoidCallback("Delete address failed", callback));
    }

    private static class VoidCallback implements Callback<Void> {
        private final String fallbackMessage;
        private final ResultCallback<Void> callback;

        private VoidCallback(String fallbackMessage, ResultCallback<Void> callback) {
            this.fallbackMessage = fallbackMessage;
            this.callback = callback;
        }

        @Override
        public void onResponse(Call<Void> call, Response<Void> response) {
            if (response.isSuccessful()) {
                callback.onSuccess(null);
            } else {
                callback.onError(fallbackMessage);
            }
        }

        @Override
        public void onFailure(Call<Void> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : fallbackMessage);
        }
    }
}
