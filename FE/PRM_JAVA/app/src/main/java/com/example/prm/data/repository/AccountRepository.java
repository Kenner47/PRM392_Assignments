package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.AccountApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.ProfileModels;
import com.example.prm.utils.ResultCallback;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class AccountRepository {

    private final AccountApi accountApi = RetrofitClient.createService(AccountApi.class);

    public void getProfile(ResultCallback<ProfileModels.ProfileResponse> callback) {
        accountApi.getProfile().enqueue(new Callback<ApiResponse<ProfileModels.ProfileResponse>>() {
            @Override
            public void onResponse(Call<ApiResponse<ProfileModels.ProfileResponse>> call,
                                   Response<ApiResponse<ProfileModels.ProfileResponse>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to load profile"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<ProfileModels.ProfileResponse>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
            }
        });
    }

    public void updateProfile(ProfileModels.UpdateProfileRequest request,
                              ResultCallback<ProfileModels.ProfileResponse> callback) {
        accountApi.updateProfile(request).enqueue(new Callback<ApiResponse<ProfileModels.ProfileResponse>>() {
            @Override
            public void onResponse(Call<ApiResponse<ProfileModels.ProfileResponse>> call,
                                   Response<ApiResponse<ProfileModels.ProfileResponse>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to update profile"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<ProfileModels.ProfileResponse>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
            }
        });
    }
}
