package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.BrandApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.CatalogModels;
import com.example.prm.utils.ResultCallback;

import java.util.Collections;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class BrandRepository {

    private final BrandApi brandApi = RetrofitClient.createService(BrandApi.class);

    public void getAllBrands(ResultCallback<java.util.List<CatalogModels.BrandDto>> callback) {
        brandApi.getAllBrands().enqueue(new Callback<ApiResponse<CatalogModels.BrandResponse>>() {
            @Override
            public void onResponse(Call<ApiResponse<CatalogModels.BrandResponse>> call,
                                   Response<ApiResponse<CatalogModels.BrandResponse>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData().brands != null
                            ? response.body().getData().brands : Collections.emptyList());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to load brands"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<CatalogModels.BrandResponse>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Error loading brands");
            }
        });
    }

    public void createBrand(String brandName, String description, String logoUrl, String country, boolean isActive, ResultCallback<CatalogModels.BrandDto> callback) {
        brandApi.createBrand(new BrandApi.CreateBrandRequest(brandName, description, logoUrl, country, isActive))
                .enqueue(new BrandItemCallback(callback, "Failed to create brand"));
    }

    public void updateBrand(String brandId, String brandName, String description, String logoUrl, String country, boolean isActive, ResultCallback<CatalogModels.BrandDto> callback) {
        brandApi.updateBrand(new BrandApi.UpdateBrandRequest(brandId, brandName, description, logoUrl, country, isActive))
                .enqueue(new BrandItemCallback(callback, "Failed to update brand"));
    }

    public void deleteBrand(String brandId, ResultCallback<Void> callback) {
        brandApi.deleteBrand(brandId).enqueue(new Callback<ApiResponse<Boolean>>() {
            @Override
            public void onResponse(Call<ApiResponse<Boolean>> call, Response<ApiResponse<Boolean>> response) {
                if (response.isSuccessful() && response.body() != null && response.body().isSuccess()) {
                    callback.onSuccess(null);
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to delete brand"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<Boolean>> call, Throwable t) {
                callback.onError(t.getMessage() != null ? t.getMessage() : "Failed to delete brand");
            }
        });
    }

    private static class BrandItemCallback implements Callback<ApiResponse<CatalogModels.BrandDto>> {
        private final ResultCallback<CatalogModels.BrandDto> callback;
        private final String fallbackMessage;

        private BrandItemCallback(ResultCallback<CatalogModels.BrandDto> callback, String fallbackMessage) {
            this.callback = callback;
            this.fallbackMessage = fallbackMessage;
        }

        @Override
        public void onResponse(Call<ApiResponse<CatalogModels.BrandDto>> call,
                               Response<ApiResponse<CatalogModels.BrandDto>> response) {
            if (response.isSuccessful() && response.body() != null &&
                    response.body().isSuccess() && response.body().getData() != null) {
                callback.onSuccess(response.body().getData());
            } else {
                callback.onError(RepositoryHelper.parseError(response, fallbackMessage));
            }
        }

        @Override
        public void onFailure(Call<ApiResponse<CatalogModels.BrandDto>> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Error");
        }
    }
}
