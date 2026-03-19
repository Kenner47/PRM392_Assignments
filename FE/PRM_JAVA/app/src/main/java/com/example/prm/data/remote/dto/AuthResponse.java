package com.example.prm.data.remote.dto;

import com.google.gson.annotations.SerializedName;

public class AuthResponse {

    @SerializedName("accessToken")
    private String accessToken;

    @SerializedName("refreshToken")
    private String refreshToken;

    @SerializedName("expiresAt")
    private String expiresAt;

    @SerializedName("user")
    private UserInfo user;

    @SerializedName("message")
    private String message;

    public String getAccessToken() {
        return accessToken;
    }

    public String getRefreshToken() {
        return refreshToken;
    }

    public String getExpiresAt() {
        return expiresAt;
    }

    public UserInfo getUser() {
        return user;
    }

    public String getMessage() {
        return message;
    }
}
