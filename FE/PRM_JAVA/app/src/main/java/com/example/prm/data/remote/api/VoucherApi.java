package com.example.prm.data.remote.api;

import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.VoucherModels;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;
import retrofit2.http.Query;

public interface VoucherApi {

    @GET("Voucher/all")
    Call<ApiResponse<VoucherModels.VoucherListResp>> getAllVouchers(
            @Query("Page") int page,
            @Query("PageSize") int pageSize
    );

    @GET("Voucher/{id}")
    Call<ApiResponse<VoucherModels.VoucherResp>> getVoucherById(@Path("id") String id);

    @POST("Voucher")
    Call<ApiResponse<VoucherModels.VoucherResp>> createVoucher(@Body VoucherModels.CreateVoucherReq request);

    @PUT("Voucher")
    Call<ApiResponse<VoucherModels.VoucherResp>> updateVoucher(@Body VoucherModels.UpdateVoucherReq request);

    @DELETE("Voucher/{id}")
    Call<ApiResponse<Boolean>> deleteVoucher(@Path("id") String id);
}
