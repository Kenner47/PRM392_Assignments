package com.example.prm.ui.admin;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.example.prm.data.remote.dto.VoucherModels;
import com.example.prm.data.repository.VoucherRepository;
import com.example.prm.databinding.FragmentAdminVouchersBinding;
import com.example.prm.databinding.ItemActionCardBinding;
import com.example.prm.utils.ResultCallback;

import java.util.List;

public class AdminVouchersFragment extends Fragment {

    private FragmentAdminVouchersBinding binding;
    private final VoucherRepository voucherRepository = new VoucherRepository();
    private String editingVoucherId;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentAdminVouchersBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonSave.setOnClickListener(v -> saveVoucher());
        binding.buttonClear.setOnClickListener(v -> resetForm());
        loadVouchers();
        resetForm();
    }

    private void loadVouchers() {
        voucherRepository.getAllVouchers(new ResultCallback<VoucherModels.VoucherListResp>() {
            @Override
            public void onSuccess(VoucherModels.VoucherListResp data) {
                renderVouchers(data != null ? data.vouchers : null);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void renderVouchers(List<VoucherModels.VoucherResp> vouchers) {
        binding.containerVouchers.removeAllViews();
        if (vouchers == null) {
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (VoucherModels.VoucherResp voucher : vouchers) {
            ItemActionCardBinding itemBinding = ItemActionCardBinding.inflate(inflater, binding.containerVouchers, false);
            itemBinding.textTitle.setText(voucher.code + " | " + voucher.name);
            itemBinding.textSubtitle.setText("Amount: " + voucher.discountAmount + " | Percent: "
                    + voucher.discountPercentage + "\nValid: " + voucher.startDate + " -> " + voucher.endDate);
            itemBinding.buttonPrimary.setText("Edit");
            itemBinding.buttonPrimary.setOnClickListener(v -> fillForm(voucher));
            itemBinding.buttonSecondary.setVisibility(View.VISIBLE);
            itemBinding.buttonSecondary.setText("Delete");
            itemBinding.buttonSecondary.setOnClickListener(v ->
                    voucherRepository.deleteVoucher(voucher.id, new ResultCallback<Boolean>() {
                        @Override
                        public void onSuccess(Boolean data) {
                            Toast.makeText(requireContext(), "Voucher deleted", Toast.LENGTH_SHORT).show();
                            loadVouchers();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    })
            );
            itemBinding.buttonTertiary.setVisibility(View.GONE);
            binding.containerVouchers.addView(itemBinding.getRoot());
        }
    }

    private void saveVoucher() {
        String code = textOf(binding.editCode);
        String name = textOf(binding.editName);
        String description = textOf(binding.editDescription);
        double amount = parseDouble(textOf(binding.editDiscountAmount));
        double percent = parseDouble(textOf(binding.editDiscountPercentage));
        double minOrder = parseDouble(textOf(binding.editMinOrder));
        double maxDiscount = parseDouble(textOf(binding.editMaxDiscount));
        int usageLimit = parseInt(textOf(binding.editUsageLimit));
        String startDate = normalizeDate(textOf(binding.editStartDate), true);
        String endDate = normalizeDate(textOf(binding.editEndDate), false);

        boolean isUpdate = editingVoucherId != null;

        if (!isUpdate) {
            VoucherModels.CreateVoucherReq request = new VoucherModels.CreateVoucherReq(
                    code, name, description, amount, percent, minOrder, maxDiscount,
                    usageLimit, startDate, endDate, true
            );
            voucherRepository.createVoucher(request, itemResultCallback(false));
        } else {
            VoucherModels.UpdateVoucherReq request = new VoucherModels.UpdateVoucherReq(
                    editingVoucherId, code, name, description, amount, percent, minOrder,
                    maxDiscount, usageLimit, startDate, endDate, true
            );
            voucherRepository.updateVoucher(request, itemResultCallback(true));
        }
    }

    private ResultCallback<VoucherModels.VoucherResp> itemResultCallback(boolean isUpdate) {
        return new ResultCallback<VoucherModels.VoucherResp>() {
            @Override
            public void onSuccess(VoucherModels.VoucherResp data) {
                Toast.makeText(requireContext(), isUpdate ? "Voucher updated" : "Voucher created", Toast.LENGTH_SHORT).show();
                resetForm();
                loadVouchers();
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        };
    }

    private void fillForm(VoucherModels.VoucherResp voucher) {
        editingVoucherId = voucher.id;
        binding.textEditorTitle.setText("Edit Voucher");
        binding.textEditorSubtitle.setText("Update code, validity and discount rules for " + voucher.code + ".");
        binding.editCode.setText(voucher.code);
        binding.editName.setText(voucher.name);
        binding.editDescription.setText(voucher.description);
        binding.editDiscountAmount.setText(String.valueOf(voucher.discountAmount));
        binding.editDiscountPercentage.setText(String.valueOf(voucher.discountPercentage));
        binding.editMinOrder.setText(String.valueOf(voucher.minimumOrderAmount));
        binding.editMaxDiscount.setText(String.valueOf(voucher.maximumDiscountAmount));
        binding.editUsageLimit.setText(String.valueOf(voucher.usageLimit));
        binding.editStartDate.setText(shortDate(voucher.startDate));
        binding.editEndDate.setText(shortDate(voucher.endDate));
        binding.buttonSave.setText("Update");
        binding.buttonClear.setText("New Voucher");
    }

    private void resetForm() {
        editingVoucherId = null;
        binding.textEditorTitle.setText("Add New Voucher");
        binding.textEditorSubtitle.setText("Create a campaign first, then return here later to revise amounts or active dates.");
        binding.editCode.setText("");
        binding.editName.setText("");
        binding.editDescription.setText("");
        binding.editDiscountAmount.setText("");
        binding.editDiscountPercentage.setText("");
        binding.editMinOrder.setText("");
        binding.editMaxDiscount.setText("");
        binding.editUsageLimit.setText("");
        binding.editStartDate.setText("");
        binding.editEndDate.setText("");
        binding.buttonSave.setText("Create Voucher");
        binding.buttonClear.setText("Start Fresh");
        showError(null);
    }

    private String shortDate(String value) {
        return value != null && value.length() >= 10 ? value.substring(0, 10) : value;
    }

    private String normalizeDate(String value, boolean isStart) {
        if (value == null || value.trim().isEmpty()) {
            return "";
        }
        if (value.length() == 10) {
            return value + (isStart ? "T00:00:00.000Z" : "T23:59:59.999Z");
        }
        return value;
    }

    private String textOf(com.google.android.material.textfield.TextInputEditText editText) {
        return editText.getText() != null ? editText.getText().toString().trim() : "";
    }

    private double parseDouble(String value) {
        try {
            return Double.parseDouble(value);
        } catch (Exception ignored) {
            return 0.0;
        }
    }

    private int parseInt(String value) {
        try {
            return Integer.parseInt(value);
        } catch (Exception ignored) {
            return 0;
        }
    }

    private void showError(String message) {
        boolean visible = message != null && !message.trim().isEmpty();
        binding.textError.setVisibility(visible ? View.VISIBLE : View.GONE);
        binding.textError.setText(visible ? message : "");
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        binding = null;
    }
}
