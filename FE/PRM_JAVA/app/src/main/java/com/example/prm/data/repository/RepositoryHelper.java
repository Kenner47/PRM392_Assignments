package com.example.prm.data.repository;

import com.example.prm.data.remote.dto.ApiResponse;
import com.google.gson.Gson;

import retrofit2.Response;

final class RepositoryHelper {

    private static final Gson GSON = new Gson();

    private RepositoryHelper() {
    }

    static String parseError(Response<?> response, String fallbackMessage) {
        String errorMessage = "HTTP " + response.code() + ": " + fallbackMessage;
        try {
            if (response.errorBody() != null) {
                ApiResponse<?> apiResponse = GSON.fromJson(response.errorBody().string(), ApiResponse.class);
                if (apiResponse != null && apiResponse.getMessage() != null) {
                    errorMessage = apiResponse.getMessage();
                }
            }
        } catch (Exception ignored) {
        }
        return errorMessage;
    }
}
