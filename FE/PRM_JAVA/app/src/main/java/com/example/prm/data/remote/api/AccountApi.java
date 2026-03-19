package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.ProfileModels;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.PUT;

public interface AccountApi {

    @GET("Account/profile")
    Call<ApiResponse<ProfileModels.ProfileResponse>> getProfile();

    @PUT("Account/profile")
    Call<ApiResponse<ProfileModels.ProfileResponse>> updateProfile(
            @Body ProfileModels.UpdateProfileRequest request
    );
}
