package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.AddressModels;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.PATCH;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;

public interface AddressApi {

    @POST("Address")
    Call<Void> createAddress(@Body AddressModels.CreateAddressRequest request);

    @GET("Address")
    Call<AddressModels.AddressListResponse> getAddresses();

    @PATCH("Address/{id}/set-default")
    Call<Void> setDefaultAddress(@Path("id") String id);

    @DELETE("Address/{id}")
    Call<Void> deleteAddress(@Path("id") String id);

    @PUT("Address")
    Call<Void> updateAddress(@Body AddressModels.CreateAddressRequest request);
}
