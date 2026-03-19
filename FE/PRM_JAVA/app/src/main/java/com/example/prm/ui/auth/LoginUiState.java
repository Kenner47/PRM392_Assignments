package com.example.prm.ui.auth;

public class LoginUiState {

    private final boolean isLoading;
    private final boolean loginSuccess;
    private final String errorMessage;

    public LoginUiState() {
        this(false, false, null);
    }

    public LoginUiState(boolean isLoading, boolean loginSuccess, String errorMessage) {
        this.isLoading = isLoading;
        this.loginSuccess = loginSuccess;
        this.errorMessage = errorMessage;
    }

    public boolean isLoading() {
        return isLoading;
    }

    public boolean isLoginSuccess() {
        return loginSuccess;
    }

    public String getErrorMessage() {
        return errorMessage;
    }
}
