package com.example.prm.data.remote.dto;

import com.google.gson.annotations.SerializedName;

public class RegisterRequest {

    @SerializedName("email")
    private final String email;

    @SerializedName("password")
    private final String password;

    @SerializedName("confirmPassword")
    private final String confirmPassword;

    @SerializedName("fullName")
    private final String fullName;

    @SerializedName("phone")
    private final String phone;

    public RegisterRequest(String email, String password, String confirmPassword, String fullName, String phone) {
        this.email = email;
        this.password = password;
        this.confirmPassword = confirmPassword;
        this.fullName = fullName;
        this.phone = phone;
    }
}
