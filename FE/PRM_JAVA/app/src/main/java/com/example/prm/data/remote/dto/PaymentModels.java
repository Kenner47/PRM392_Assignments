package com.example.prm.data.remote.dto;

public final class PaymentModels {

    private PaymentModels() {
    }

    public static class CreateMomoRequest {
        public final String orderId;
        public final long amount;
        public final String orderInfo;
        public final String extraData;

        public CreateMomoRequest(String orderId, long amount, String orderInfo, String extraData) {
            this.orderId = orderId;
            this.amount = amount;
            this.orderInfo = orderInfo;
            this.extraData = extraData;
        }
    }

    public static class MomoResponse {
        public String payUrl;
    }
}
