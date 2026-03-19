package com.example.prm.data.repository;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.remote.api.ProductApi;
import com.example.prm.data.remote.dto.ApiResponse;
import com.example.prm.data.remote.dto.ProductModels;
import com.example.prm.utils.ResultCallback;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class ProductRepository {

    private final ProductApi productApi = RetrofitClient.createService(ProductApi.class);

    public void getProducts(int page, int pageSize, String search, String categoryId, String brandId,
                            String sortBy, boolean isAscending,
                            ResultCallback<ProductModels.ProductListResponse> callback) {
        productApi.getProducts(page, pageSize, search, categoryId, brandId, sortBy, isAscending)
                .enqueue(new Callback<ApiResponse<ProductModels.ProductListResponse>>() {
                    @Override
                    public void onResponse(Call<ApiResponse<ProductModels.ProductListResponse>> call,
                                           Response<ApiResponse<ProductModels.ProductListResponse>> response) {
                        if (response.isSuccessful() && response.body() != null &&
                                response.body().isSuccess() && response.body().getData() != null) {
                            callback.onSuccess(response.body().getData());
                        } else {
                            callback.onError(RepositoryHelper.parseError(response, "Failed to fetch products"));
                        }
                    }

                    @Override
                    public void onFailure(Call<ApiResponse<ProductModels.ProductListResponse>> call, Throwable throwable) {
                        callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
                    }
                });
    }

    public void getProductById(String id, ResultCallback<ProductModels.ProductResp> callback) {
        productApi.getProductById(id).enqueue(new Callback<ApiResponse<ProductModels.ProductResp>>() {
            @Override
            public void onResponse(Call<ApiResponse<ProductModels.ProductResp>> call,
                                   Response<ApiResponse<ProductModels.ProductResp>> response) {
                if (response.isSuccessful() && response.body() != null &&
                        response.body().isSuccess() && response.body().getData() != null) {
                    callback.onSuccess(response.body().getData());
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to get product"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<ProductModels.ProductResp>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
            }
        });
    }

    public void createProduct(String categoryId, String brandId, String productName, String slug,
                              String description, double basePrice, String imageUrl,
                              ResultCallback<ProductModels.ProductResp> callback) {
        ProductApi.CreateProductRequest request = new ProductApi.CreateProductRequest(
                categoryId,
                brandId,
                productName,
                slug,
                description,
                basePrice,
                true,
                null,
                parseImageUrls(imageUrl)
        );
        productApi.createProduct(request).enqueue(new ProductMutationCallback(callback, "Failed to create product"));
    }

    public void updateProduct(String id, String categoryId, String brandId, String productName, String slug,
                              String description, double basePrice, boolean isActive, String imageUrl,
                              ResultCallback<ProductModels.ProductResp> callback) {
        ProductApi.UpdateProductRequest request = new ProductApi.UpdateProductRequest(
                id,
                categoryId,
                brandId,
                productName,
                slug,
                description,
                basePrice,
                isActive,
                parseImageUrls(imageUrl)
        );
        productApi.updateProduct(request).enqueue(new ProductMutationCallback(callback, "Failed to update product"));
    }

    public void deleteProduct(String id, ResultCallback<Boolean> callback) {
        productApi.deleteProduct(id).enqueue(new Callback<ApiResponse<Boolean>>() {
            @Override
            public void onResponse(Call<ApiResponse<Boolean>> call, Response<ApiResponse<Boolean>> response) {
                if (response.isSuccessful() && response.body() != null && response.body().isSuccess()) {
                    callback.onSuccess(Boolean.TRUE);
                } else {
                    callback.onError(RepositoryHelper.parseError(response, "Failed to delete product"));
                }
            }

            @Override
            public void onFailure(Call<ApiResponse<Boolean>> call, Throwable throwable) {
                callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
            }
        });
    }

    public void addVariant(String productId, String sku, String size, String color, String weight,
                           String gripSize, String stringTension, int stockQuantity, double priceAdjustment,
                           ResultCallback<ProductModels.ProductVariantResp> callback) {
        ProductApi.CreateProductVariantRequest request = new ProductApi.CreateProductVariantRequest(
                sku,
                normalizeText(size),
                normalizeText(color),
                normalizeText(weight),
                normalizeText(gripSize),
                normalizeText(stringTension),
                null,
                null,
                priceAdjustment,
                stockQuantity,
                true
        );
        productApi.addProductVariant(productId, request)
                .enqueue(new ProductVariantMutationCallback(callback, "Failed to add variant"));
    }

    public void updateVariant(String variantId, String size, String color, int stockQuantity,
                              double priceAdjustment, boolean isActive,
                              ResultCallback<ProductModels.ProductVariantResp> callback) {
        ProductApi.UpdateProductVariantRequest request = new ProductApi.UpdateProductVariantRequest(
                variantId,
                normalizeText(size),
                normalizeText(color),
                priceAdjustment,
                stockQuantity,
                isActive
        );
        productApi.updateProductVariant(request)
                .enqueue(new ProductVariantMutationCallback(callback, "Failed to update variant"));
    }

    private List<String> parseImageUrls(String imageUrlInput) {
        if (imageUrlInput == null || imageUrlInput.trim().isEmpty()) {
            return null;
        }

        String[] rawParts = imageUrlInput.split("[,\\r\\n]+");
        List<String> imageUrls = new ArrayList<>();
        for (String rawPart : rawParts) {
            String part = rawPart != null ? rawPart.trim() : "";
            if (!part.isEmpty()) {
                imageUrls.add(part);
            }
        }
        return imageUrls.isEmpty() ? null : imageUrls;
    }

    private String normalizeText(String value) {
        if (value == null) {
            return null;
        }
        String normalized = value.trim();
        return normalized.isEmpty() ? null : normalized;
    }

    private static class ProductMutationCallback implements Callback<ApiResponse<ProductModels.ProductResp>> {

        private final ResultCallback<ProductModels.ProductResp> callback;
        private final String fallbackMessage;

        private ProductMutationCallback(ResultCallback<ProductModels.ProductResp> callback, String fallbackMessage) {
            this.callback = callback;
            this.fallbackMessage = fallbackMessage;
        }

        @Override
        public void onResponse(Call<ApiResponse<ProductModels.ProductResp>> call,
                               Response<ApiResponse<ProductModels.ProductResp>> response) {
            if (response.isSuccessful() && response.body() != null &&
                    response.body().isSuccess() && response.body().getData() != null) {
                callback.onSuccess(response.body().getData());
            } else {
                callback.onError(RepositoryHelper.parseError(response, fallbackMessage));
            }
        }

        @Override
        public void onFailure(Call<ApiResponse<ProductModels.ProductResp>> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
        }
    }

    private static class ProductVariantMutationCallback implements Callback<ApiResponse<ProductModels.ProductVariantResp>> {

        private final ResultCallback<ProductModels.ProductVariantResp> callback;
        private final String fallbackMessage;

        private ProductVariantMutationCallback(ResultCallback<ProductModels.ProductVariantResp> callback,
                                               String fallbackMessage) {
            this.callback = callback;
            this.fallbackMessage = fallbackMessage;
        }

        @Override
        public void onResponse(Call<ApiResponse<ProductModels.ProductVariantResp>> call,
                               Response<ApiResponse<ProductModels.ProductVariantResp>> response) {
            if (response.isSuccessful() && response.body() != null &&
                    response.body().isSuccess() && response.body().getData() != null) {
                callback.onSuccess(response.body().getData());
            } else {
                callback.onError(RepositoryHelper.parseError(response, fallbackMessage));
            }
        }

        @Override
        public void onFailure(Call<ApiResponse<ProductModels.ProductVariantResp>> call, Throwable throwable) {
            callback.onError(throwable.getMessage() != null ? throwable.getMessage() : "Network error");
        }
    }
}
