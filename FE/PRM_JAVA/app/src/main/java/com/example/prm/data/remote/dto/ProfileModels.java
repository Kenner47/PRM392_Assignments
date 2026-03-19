package com.example.prm.data.remote.dto;

public final class ProfileModels {

    private ProfileModels() {
    }

    public static class ProfileResponse {
        public String id;
        public String email;
        public String fullName;
        public String phone;
        public String address;
        public String avatarUrl;
        public int role;
        public String roleDisplay;
        public int status;
        public String statusDisplay;
        public String createdAt;
    }

    public static class UpdateProfileRequest {
        public final String fullName;
        public final String phone;
        public final String address;
        public final String avatarUrl;

        public UpdateProfileRequest(String fullName, String phone, String address, String avatarUrl) {
            this.fullName = fullName;
            this.phone = phone;
            this.address = address;
            this.avatarUrl = avatarUrl;
        }
    }
}
