package com.example.prm.ui.auth;

public class RegisterUiState {

    private final boolean isLoading;
    private final boolean registerSuccess;
    private final String errorMessage;

    public RegisterUiState() {
        this(false, false, null);
    }

    public RegisterUiState(boolean isLoading, boolean registerSuccess, String errorMessage) {
        this.isLoading = isLoading;
        this.registerSuccess = registerSuccess;
        this.errorMessage = errorMessage;
    }

    public boolean isLoading() {
        return isLoading;
    }

    public boolean isRegisterSuccess() {
        return registerSuccess;
    }

    public String getErrorMessage() {
        return errorMessage;
    }
}
