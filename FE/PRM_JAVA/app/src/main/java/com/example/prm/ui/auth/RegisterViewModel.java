package com.example.prm.ui.auth;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import com.example.prm.data.remote.dto.AuthResponse;
import com.example.prm.data.repository.AuthRepository;
import com.example.prm.data.session.SessionManager;
import com.example.prm.utils.ResultCallback;

public class RegisterViewModel extends ViewModel {

    private final AuthRepository authRepository = new AuthRepository();
    private final MutableLiveData<RegisterUiState> uiState = new MutableLiveData<>(new RegisterUiState());

    private SessionManager sessionManager;

    public LiveData<RegisterUiState> getUiState() {
        return uiState;
    }

    public void setSessionManager(SessionManager sessionManager) {
        this.sessionManager = sessionManager;
    }

    public void register(String fullName, String email, String password, String phone) {
        String safeFullName = fullName != null ? fullName.trim() : "";
        String safeEmail = email != null ? email.trim() : "";
        String safePassword = password != null ? password.trim() : "";
        String safePhone = phone != null ? phone.trim() : "";

        if (safeFullName.isEmpty() || safeEmail.isEmpty() || safePassword.isEmpty()) {
            uiState.setValue(new RegisterUiState(false, false, "Vui lòng nhập đầy đủ thông tin!"));
            return;
        }

        if (safePassword.length() < 6) {
            uiState.setValue(new RegisterUiState(false, false, "Mật khẩu ít nhất 6 ký tự!"));
            return;
        }

        uiState.setValue(new RegisterUiState(true, false, null));
        authRepository.register(safeFullName, safeEmail, safePassword, safePhone, new ResultCallback<AuthResponse>() {
            @Override
            public void onSuccess(AuthResponse data) {
                if (sessionManager != null) {
                    sessionManager.saveAuthResponse(data);
                }
                uiState.postValue(new RegisterUiState(false, true, null));
            }

            @Override
            public void onError(String message) {
                uiState.postValue(new RegisterUiState(false, false, message));
            }
        });
    }
}
