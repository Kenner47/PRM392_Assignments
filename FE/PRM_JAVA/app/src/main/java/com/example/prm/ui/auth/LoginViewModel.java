package com.example.prm.ui.auth;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import com.example.prm.data.remote.dto.AuthResponse;
import com.example.prm.data.repository.AuthRepository;
import com.example.prm.data.session.SessionManager;
import com.example.prm.utils.ResultCallback;

public class LoginViewModel extends ViewModel {

    private final AuthRepository authRepository = new AuthRepository();
    private final MutableLiveData<LoginUiState> uiState = new MutableLiveData<>(new LoginUiState());

    private SessionManager sessionManager;

    public LiveData<LoginUiState> getUiState() {
        return uiState;
    }

    public void setSessionManager(SessionManager sessionManager) {
        this.sessionManager = sessionManager;
    }

    public void login(String email, String password) {
        String safeEmail = email != null ? email.trim() : "";
        String safePassword = password != null ? password.trim() : "";

        if (safeEmail.isEmpty() || safePassword.isEmpty()) {
            uiState.setValue(new LoginUiState(false, false, "Vui lòng nhập đầy đủ thông tin!"));
            return;
        }

        if (safePassword.length() < 6) {
            uiState.setValue(new LoginUiState(false, false, "Mật khẩu ít nhất 6 ký tự!"));
            return;
        }

        uiState.setValue(new LoginUiState(true, false, null));
        authRepository.login(safeEmail, safePassword, new ResultCallback<AuthResponse>() {
            @Override
            public void onSuccess(AuthResponse data) {
                if (sessionManager != null) {
                    sessionManager.saveAuthResponse(data);
                }
                uiState.postValue(new LoginUiState(false, true, null));
            }

            @Override
            public void onError(String message) {
                uiState.postValue(new LoginUiState(false, false, message));
            }
        });
    }
}
