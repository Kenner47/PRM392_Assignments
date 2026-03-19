package com.example.prm.data.remote.dto;

import java.util.List;

public final class AddressModels {

    private AddressModels() {
    }

    public static class AddressResponse {
        public String id;
        public String recipientName;
        public String phone;
        public String province;
        public String district;
        public String ward;
        public String detailAddress;
        public String fullAddress;
        public boolean isDefault;
    }

    public static class AddressListResponse {
        public boolean success;
        public int code;
        public String message;
        public List<AddressResponse> data;
    }

    public static class CreateAddressRequest {
        public final String id;
        public final String recipientName;
        public final String phone;
        public final String province;
        public final String district;
        public final String ward;
        public final String detailAddress;
        public final boolean isDefault;

        public CreateAddressRequest(
                String id,
                String recipientName,
                String phone,
                String province,
                String district,
                String ward,
                String detailAddress,
                boolean isDefault
        ) {
            this.id = id;
            this.recipientName = recipientName;
            this.phone = phone;
            this.province = province;
            this.district = district;
            this.ward = ward;
            this.detailAddress = detailAddress;
            this.isDefault = isDefault;
        }
    }
}
