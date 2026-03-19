package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.AuthApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.AuthResponse;
import com.example.prm.data.remote.dto.LoginRequest;
import com.example.prm.data.remote.dto.RegisterRequest;
import com.example.prm.utils.ResultCallback;
import com.google.gson.Gson;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class AuthRepository {

    private final AuthApi authApi = RetrofitClient.createService(AuthApi.class);
    private final Gson gson = new Gson();

    public void login(String email, String password, ResultCallback<AuthResponse> callback) {
        authApi.login(new LoginRequest(email, password)).enqueue(new Callback<ApiResponse<AuthResponse>>() {
            @Override
            public void onResponse(Call<ApiResponse<AuthResponse>> call, Response<ApiResponse<AuthResponse>> response) {
                handleResponse(response, "Login failed", callback);
            }

            @Override
            public void onFailure(Call<ApiResponse<AuthResponse>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Connection error");
            }
        });
    }

    public void register(String fullName, String email, String password, String phone, ResultCallback<AuthResponse> callback) {
        authApi.register(new RegisterRequest(email, password, password, fullName, phone))
                .enqueue(new Callback<ApiResponse<AuthResponse>>() {
                    @Override
                    public void onResponse(Call<ApiResponse<AuthResponse>> call, Response<ApiResponse<AuthResponse>> response) {
                        handleResponse(response, "Registration failed", callback);
                    }

                    @Override
                    public void onFailure(Call<ApiResponse<AuthResponse>> call, Throwable throwable) {
                        callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Connection error");
                    }
                });
    }

    private void handleResponse(
            Response<ApiResponse<AuthResponse>> response,
            String fallbackMessage,
            ResultCallback<AuthResponse> callback
    ) {
        if (response.isSuccessful() && response.body() != null) {
            ApiResponse<AuthResponse> apiResponse = response.body();
            if (apiResponse.isSuccess() && apiResponse.getData() != null) {
                callback.onSuccess(apiResponse.getData());
            } else {
                callback.onError(apiResponse.getMessage() != null ? apiResponse.getMessage() : fallbackMessage);
            }
            return;
        }

        String errorMessage = "HTTP " + response.code() + ": " + fallbackMessage;
        try {
            if (response.errorBody() != null) {
                ApiResponse<?> errorResponse = gson.fromJson(response.errorBody().string(), ApiResponse.class);
                if (errorResponse != null && errorResponse.getMessage() != null) {
                    errorMessage = errorResponse.getMessage();
                }
            }
        } catch (Exception ignored) {
        }
        callback.onError(errorMessage);
    }
}
