package com.example.prm.data.session;

import android.content.Context;
import android.content.SharedPreferences;
import android.text.TextUtils;

import com.example.prm.data.remote.dto.AuthResponse;
import com.example.prm.utils.TokenManager;

public class SessionManager {

    private static final String PREF_NAME = "badmini_session";
    private static final String KEY_ACCESS_TOKEN = "access_token";
    private static final String KEY_REFRESH_TOKEN = "refresh_token";
    private static final String KEY_EXPIRES_AT = "expires_at";
    private static final String KEY_USER_ID = "user_id";
    private static final String KEY_EMAIL = "email";
    private static final String KEY_NAME = "full_name";
    private static final String KEY_PHONE = "phone";
    private static final String KEY_AVATAR = "avatar";
    private static final String KEY_ROLE = "user_role";

    private final SharedPreferences sharedPreferences;

    public SessionManager(Context context) {
        sharedPreferences = context.getSharedPreferences(PREF_NAME, Context.MODE_PRIVATE);
    }

    public void saveAuthResponse(AuthResponse authResponse) {
        if (authResponse == null || authResponse.getUser() == null) {
            return;
        }

        SharedPreferences.Editor editor = sharedPreferences.edit();
        editor.putString(KEY_ACCESS_TOKEN, authResponse.getAccessToken());
        editor.putString(KEY_REFRESH_TOKEN, authResponse.getRefreshToken());
        editor.putString(KEY_EXPIRES_AT, authResponse.getExpiresAt());
        editor.putString(KEY_USER_ID, authResponse.getUser().getId());
        editor.putString(KEY_EMAIL, authResponse.getUser().getEmail());
        editor.putString(KEY_NAME, authResponse.getUser().getFullName());
        editor.putString(KEY_PHONE, authResponse.getUser().getPhone());
        editor.putString(KEY_AVATAR, authResponse.getUser().getAvatarUrl());
        editor.putString(KEY_ROLE, authResponse.getUser().getRole());
        editor.apply();

        TokenManager.saveToken(authResponse.getAccessToken());
    }

    public String getAccessToken() {
        return sharedPreferences.getString(KEY_ACCESS_TOKEN, null);
    }

    public String getName() {
        return sharedPreferences.getString(KEY_NAME, null);
    }

    public String getRole() {
        return sharedPreferences.getString(KEY_ROLE, null);
    }

    public boolean isAdmin() {
        String role = getRole();
        if (TextUtils.isEmpty(role)) {
            return false;
        }

        String normalized = role.toLowerCase();
        return "admin".equals(normalized) || "1".equals(role) || normalized.contains("admin");
    }

    public boolean isLoggedIn() {
        return !TextUtils.isEmpty(getAccessToken());
    }

    public void logout() {
        sharedPreferences.edit().clear().apply();
        TokenManager.clear();
    }
}
