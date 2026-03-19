package com.example.prm.data.remote.dto;

public final class VoucherModels {

    private VoucherModels() {
    }

    public static class VoucherResp {
        public String id;
        public String code;
        public String name;
        public String description;
        public double discountAmount;
        public double discountPercentage;
        public double minimumOrderAmount;
        public double maximumDiscountAmount;
        public int usageLimit;
        public int usedCount;
        public String startDate;
        public String endDate;
        public boolean isActive;
        public boolean isValid;
        public String invalidReason;
    }

    public static class VoucherListResp {
        public java.util.List<VoucherResp> vouchers;
        public ProductModels.PaginationResp pagination;
    }

    public static class CreateVoucherReq {
        public final String code;
        public final String name;
        public final String description;
        public final double discountAmount;
        public final double discountPercentage;
        public final double minimumOrderAmount;
        public final double maximumDiscountAmount;
        public final int usageLimit;
        public final String startDate;
        public final String endDate;
        public final boolean isActive;

        public CreateVoucherReq(String code, String name, String description, double discountAmount,
                                double discountPercentage, double minimumOrderAmount, double maximumDiscountAmount,
                                int usageLimit, String startDate, String endDate, boolean isActive) {
            this.code = code;
            this.name = name;
            this.description = description;
            this.discountAmount = discountAmount;
            this.discountPercentage = discountPercentage;
            this.minimumOrderAmount = minimumOrderAmount;
            this.maximumDiscountAmount = maximumDiscountAmount;
            this.usageLimit = usageLimit;
            this.startDate = startDate;
            this.endDate = endDate;
            this.isActive = isActive;
        }
    }

    public static class UpdateVoucherReq {
        public final String id;
        public final String code;
        public final String name;
        public final String description;
        public final double discountAmount;
        public final double discountPercentage;
        public final double minimumOrderAmount;
        public final double maximumDiscountAmount;
        public final int usageLimit;
        public final String startDate;
        public final String endDate;
        public final boolean isActive;

        public UpdateVoucherReq(String id, String code, String name, String description, double discountAmount,
                                double discountPercentage, double minimumOrderAmount, double maximumDiscountAmount,
                                int usageLimit, String startDate, String endDate, boolean isActive) {
            this.id = id;
            this.code = code;
            this.name = name;
            this.description = description;
            this.discountAmount = discountAmount;
            this.discountPercentage = discountPercentage;
            this.minimumOrderAmount = minimumOrderAmount;
            this.maximumDiscountAmount = maximumDiscountAmount;
            this.usageLimit = usageLimit;
            this.startDate = startDate;
            this.endDate = endDate;
            this.isActive = isActive;
        }
    }
}
