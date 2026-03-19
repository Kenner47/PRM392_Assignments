package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.AuthResponse;
import com.example.prm.data.remote.dto.LoginRequest;
import com.example.prm.data.remote.dto.RegisterRequest;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.POST;

public interface AuthApi {

    @POST("Auth/login")
    Call<ApiResponse<AuthResponse>> login(@Body LoginRequest request);

    @POST("Auth/register")
    Call<ApiResponse<AuthResponse>> register(@Body RegisterRequest request);
}
