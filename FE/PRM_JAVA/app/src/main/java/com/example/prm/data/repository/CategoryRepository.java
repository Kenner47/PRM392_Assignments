package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.CategoryApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.CatalogModels;
import com.example.prm.utils.ResultCallback;

import java.util.Collections;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class CategoryRepository {

    private final CategoryApi categoryApi = RetrofitClient.createService(CategoryApi.class);

    public void getAllCategories(ResultCallback<java.util.List<CatalogModels.CategoryDto>> callback) {
        categoryApi.getAllCategories().enqueue(new Callback<ApiResponse<CatalogModels.CategoryResponse>>() {
            @Override
            public void onResponse(Call<ApiResponse<CatalogModels.CategoryResponse>> call,
                                   Response<ApiResponse<CatalogModels.CategoryResponse>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData().categories != null
                            ? response.body().getData().categories : Collections.emptyList());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to load categories"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<CatalogModels.CategoryResponse>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Error loading categories");
            }
        });
    }

    public void createCategory(String categoryName, String description, ResultCallback<CatalogModels.CategoryDto> callback) {
        categoryApi.createCategory(new CategoryApi.CreateCategoryRequest(categoryName, description))
                .enqueue(new CategoryItemCallback(callback, "Failed to create category"));
    }

    public void updateCategory(String categoryId, String categoryName, String description, ResultCallback<CatalogModels.CategoryDto> callback) {
        categoryApi.updateCategory(new CategoryApi.UpdateCategoryRequest(categoryId, categoryName, description))
                .enqueue(new CategoryItemCallback(callback, "Failed to update category"));
    }

    public void deleteCategory(String categoryId, ResultCallback<Void> callback) {
        categoryApi.deleteCategory(categoryId).enqueue(new VoidApiCallback("Failed to delete category", callback));
    }

    private static class CategoryItemCallback implements Callback<ApiResponse<CatalogModels.CategoryDto>> {
        private final ResultCallback<CatalogModels.CategoryDto> callback;
        private final String fallbackMessage;

        private CategoryItemCallback(ResultCallback<CatalogModels.CategoryDto> callback, String fallbackMessage) {
            this.callback = callback;
            this.fallbackMessage = fallbackMessage;
        }

        @Override
        public void onResponse(Call<ApiResponse<CatalogModels.CategoryDto>> call,
                               Response<ApiResponse<CatalogModels.CategoryDto>> response) {
            if (response.isSuccessful() && response.body() != null &&
                    response.body().isSuccess() && response.body().getData() != null) {
                callback.onSuccess(response.body().getData());
            } else {
                callback.onError(RepositoryHelper.parseError(response, fallbackMessage));
            }
        }

        @Override
        public void onFailure(Call<ApiResponse<CatalogModels.CategoryDto>> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Error");
        }
    }

    public static class VoidApiCallback implements Callback<ApiResponse<Boolean>> {
        private final String fallbackMessage;
        private final ResultCallback<Void> callback;

        public VoidApiCallback(String fallbackMessage, ResultCallback<Void> callback) {
            this.fallbackMessage = fallbackMessage;
            this.callback = callback;
        }

        @Override
        public void onResponse(Call<ApiResponse<Boolean>> call, Response<ApiResponse<Boolean>> response) {
            if (response.isSuccessful() && response.body() != null && response.body().isSuccess()) {
                callback.onSuccess(null);
            } else {
                callback.onError(RepositoryHelper.parseError(response, fallbackMessage));
            }
        }

        @Override
        public void onFailure(Call<ApiResponse<Boolean>> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : fallbackMessage);
        }
    }
}
