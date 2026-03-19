package com.example.prm.data.remote.dto;

import java.util.List;

public final class OrderModels {

    private OrderModels() {
    }

    public static class OrderResponse {
        public String id;
        public String orderNumber;
        public int status;
        public String statusDisplay;
        public String recipientName;
        public String recipientPhone;
        public String shippingAddress;
        public double subtotal;
        public double shippingFee;
        public double discountAmount;
        public double totalAmount;
        public String paymentMethodDisplay;
        public String paymentStatusDisplay;
        public String createdAt;
        public List<OrderDetailResponse> orderDetails;
    }

    public static class OrderDetailResponse {
        public String id;
        public String productName;
        public String variantInfo;
        public double unitPrice;
        public int quantity;
        public double subtotal;
    }

    public static class OrderListResponse {
        public boolean success;
        public int code;
        public String message;
        public OrderData data;
    }

    public static class OrderData {
        public List<OrderResponse> orders;
        public Pagination pagination;
    }

    public static class Pagination {
        public int page;
        public int pageSize;
        public int total;
    }

    public static class CreateOrderRequest {
        public final String addressId;
        public final String recipientName;
        public final String recipientPhone;
        public final String shippingAddress;
        public final String voucherId;
        public final int paymentMethod;
        public final String notes;

        public CreateOrderRequest(
                String addressId,
                String recipientName,
                String recipientPhone,
                String shippingAddress,
                String voucherId,
                int paymentMethod,
                String notes
        ) {
            this.addressId = addressId;
            this.recipientName = recipientName;
            this.recipientPhone = recipientPhone;
            this.shippingAddress = shippingAddress;
            this.voucherId = voucherId;
            this.paymentMethod = paymentMethod;
            this.notes = notes;
        }
    }
}
