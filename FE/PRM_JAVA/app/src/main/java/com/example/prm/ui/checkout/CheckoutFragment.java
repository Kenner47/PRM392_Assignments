package com.example.prm.ui.checkout;

import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.remote.dto.AddressModels;
import com.example.prm.data.remote.dto.CartModels;
import com.example.prm.data.remote.dto.OrderModels;
import com.example.prm.data.repository.AddressRepository;
import com.example.prm.data.repository.CartRepository;
import com.example.prm.data.repository.OrderRepository;
import com.example.prm.data.repository.PaymentRepository;
import com.example.prm.databinding.FragmentCheckoutBinding;
import com.example.prm.utils.ResultCallback;
import com.google.android.material.dialog.MaterialAlertDialogBuilder;

import java.text.NumberFormat;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class CheckoutFragment extends Fragment {

    private FragmentCheckoutBinding binding;
    private final AddressRepository addressRepository = new AddressRepository();
    private final OrderRepository orderRepository = new OrderRepository();
    private final CartRepository cartRepository = new CartRepository();
    private final PaymentRepository paymentRepository = new PaymentRepository();
    private final NumberFormat currencyFormat = NumberFormat.getCurrencyInstance(new Locale("vi", "VN"));

    private final List<AddressModels.AddressResponse> addresses = new ArrayList<>();
    private CartModels.CartDataDto cart;
    private AddressModels.AddressResponse selectedAddress;
    private int pendingLoadCount;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentCheckoutBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonChangeAddress.setOnClickListener(v -> showAddressPicker());
        binding.buttonPlaceOrder.setOnClickListener(v -> placeOrder());

        renderCartSummary();
        bindSelectedAddress();
        loadData();
    }

    private void loadData() {
        pendingLoadCount = 2;
        showLoading(true);
        showError(null);
        loadCart();
        loadAddresses();
    }

    private void loadCart() {
        cartRepository.getCart(new ResultCallback<CartModels.CartDataDto>() {
            @Override
            public void onSuccess(CartModels.CartDataDto data) {
                cart = data;
                renderCartSummary();
                finishLoad();
            }

            @Override
            public void onError(String message) {
                cart = null;
                renderCartSummary();
                showError(message);
                finishLoad();
            }
        });
    }

    private void loadAddresses() {
        addressRepository.getAddresses(new ResultCallback<List<AddressModels.AddressResponse>>() {
            @Override
            public void onSuccess(List<AddressModels.AddressResponse> data) {
                addresses.clear();
                if (data != null) {
                    addresses.addAll(data);
                }
                syncSelectedAddress();
                bindSelectedAddress();
                finishLoad();
            }

            @Override
            public void onError(String message) {
                addresses.clear();
                selectedAddress = null;
                bindSelectedAddress();
                showError(message);
                finishLoad();
            }
        });
    }

    private void syncSelectedAddress() {
        if (addresses.isEmpty()) {
            selectedAddress = null;
            return;
        }

        if (selectedAddress != null) {
            for (AddressModels.AddressResponse address : addresses) {
                if (address != null && address.id != null && address.id.equals(selectedAddress.id)) {
                    selectedAddress = address;
                    return;
                }
            }
        }

        for (AddressModels.AddressResponse address : addresses) {
            if (address != null && address.isDefault) {
                selectedAddress = address;
                return;
            }
        }

        selectedAddress = addresses.get(0);
    }

    private void bindSelectedAddress() {
        if (selectedAddress == null) {
            binding.textRecipientName.setText("No shipping address selected");
            binding.textRecipientPhone.setText("Add an address in profile to continue.");
            binding.textShippingAddress.setText("You can create or manage addresses from the profile screen.");
            binding.buttonChangeAddress.setEnabled(!addresses.isEmpty());
            updatePlaceOrderState();
            return;
        }

        binding.textRecipientName.setText(safe(selectedAddress.recipientName, "No recipient"));
        binding.textRecipientPhone.setText(safe(selectedAddress.phone, "No phone"));
        binding.textShippingAddress.setText(safe(selectedAddress.fullAddress, "No address"));
        binding.buttonChangeAddress.setEnabled(!addresses.isEmpty());
        updatePlaceOrderState();
    }

    private void renderCartSummary() {
        binding.containerOrderItems.removeAllViews();
        if (cart == null || cart.items == null || cart.items.isEmpty()) {
            addEmptyState(binding.containerOrderItems, "Your cart is empty.");
            binding.textTotalValue.setText(currencyFormat.format(0));
            updatePlaceOrderState();
            return;
        }

        for (int index = 0; index < cart.items.size(); index++) {
            CartModels.CartItemDto item = cart.items.get(index);
            LinearLayout itemLayout = new LinearLayout(requireContext());
            itemLayout.setOrientation(LinearLayout.VERTICAL);

            TextView nameView = new TextView(requireContext());
            nameView.setText(safe(item.productName, "Product"));
            nameView.setTextColor(ContextCompat.getColor(requireContext(), R.color.black));
            nameView.setTextSize(15f);
            nameView.setTypeface(nameView.getTypeface(), android.graphics.Typeface.BOLD);

            TextView metaView = new TextView(requireContext());
            metaView.setText(buildItemMeta(item));
            metaView.setTextColor(ContextCompat.getColor(requireContext(), R.color.prm_text_muted));
            metaView.setTextSize(13f);
            metaView.setPadding(0, dp(4), 0, 0);

            TextView totalView = new TextView(requireContext());
            totalView.setText("x" + item.quantity + "  |  " + currencyFormat.format(item.unitPrice * item.quantity));
            totalView.setTextColor(ContextCompat.getColor(requireContext(), R.color.prm_primary_dark));
            totalView.setTextSize(14f);
            totalView.setPadding(0, dp(8), 0, 0);

            itemLayout.addView(nameView);
            itemLayout.addView(metaView);
            itemLayout.addView(totalView);
            binding.containerOrderItems.addView(itemLayout);

            if (index < cart.items.size() - 1) {
                View divider = new View(requireContext());
                LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(
                        ViewGroup.LayoutParams.MATCH_PARENT,
                        dp(1)
                );
                params.topMargin = dp(14);
                params.bottomMargin = dp(14);
                divider.setLayoutParams(params);
                divider.setBackgroundColor(ContextCompat.getColor(requireContext(), R.color.prm_card_stroke));
                binding.containerOrderItems.addView(divider);
            }
        }

        binding.textTotalValue.setText(currencyFormat.format(cart.subtotal));
        updatePlaceOrderState();
    }

    private void showAddressPicker() {
        if (addresses.isEmpty()) {
            Toast.makeText(requireContext(), "No address available yet.", Toast.LENGTH_SHORT).show();
            return;
        }

        String[] labels = new String[addresses.size()];
        int selectedIndex = findSelectedIndex();
        for (int index = 0; index < addresses.size(); index++) {
            AddressModels.AddressResponse address = addresses.get(index);
            StringBuilder builder = new StringBuilder();
            builder.append(safe(address.recipientName, "Recipient"));
            builder.append(" - ");
            builder.append(safe(address.fullAddress, "No address"));
            if (address.isDefault) {
                builder.append(" (Default)");
            }
            labels[index] = builder.toString();
        }

        new MaterialAlertDialogBuilder(requireContext())
                .setTitle("Choose shipping address")
                .setSingleChoiceItems(labels, selectedIndex, (dialog, which) -> {
                    selectedAddress = addresses.get(which);
                    bindSelectedAddress();
                    dialog.dismiss();
                })
                .setNegativeButton("Cancel", null)
                .show();
    }

    private int findSelectedIndex() {
        if (selectedAddress == null) {
            return 0;
        }
        for (int index = 0; index < addresses.size(); index++) {
            AddressModels.AddressResponse address = addresses.get(index);
            if (address != null && address.id != null && address.id.equals(selectedAddress.id)) {
                return index;
            }
        }
        return 0;
    }

    private void placeOrder() {
        if (cart == null || cart.items == null || cart.items.isEmpty()) {
            showError("Cart is empty.");
            return;
        }
        if (selectedAddress == null) {
            showError("Please choose a shipping address first.");
            return;
        }

        showLoading(true);
        showError(null);

        OrderModels.CreateOrderRequest request = new OrderModels.CreateOrderRequest(
                selectedAddress.id,
                selectedAddress.recipientName,
                selectedAddress.phone,
                selectedAddress.fullAddress,
                null,
                0,
                null
        );

        orderRepository.createOrder(request, new ResultCallback<OrderModels.OrderResponse>() {
            @Override
            public void onSuccess(OrderModels.OrderResponse data) {
                createPayment(data);
            }

            @Override
            public void onError(String message) {
                showLoading(false);
                showError(message);
            }
        });
    }

    private void createPayment(@Nullable OrderModels.OrderResponse order) {
        if (order == null || order.id == null || order.id.trim().isEmpty()) {
            showLoading(false);
            showError("Order was created but missing payment information.");
            return;
        }

        paymentRepository.createMomoPayment(order.id, order.totalAmount, new ResultCallback<String>() {
            @Override
            public void onSuccess(String data) {
                showLoading(false);
                if (data == null || data.trim().isEmpty()) {
                    showError("Payment URL is empty.");
                    return;
                }
                Toast.makeText(requireContext(), "Redirecting to payment gateway...", Toast.LENGTH_SHORT).show();
                openPaymentUrl(data);
            }

            @Override
            public void onError(String message) {
                showLoading(false);
                showError(message);
            }
        });
    }

    private void openPaymentUrl(String paymentUrl) {
        startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse(paymentUrl)));
    }

    private void finishLoad() {
        pendingLoadCount = Math.max(0, pendingLoadCount - 1);
        if (pendingLoadCount == 0) {
            showLoading(false);
        }
    }

    private void updatePlaceOrderState() {
        boolean hasItems = cart != null && cart.items != null && !cart.items.isEmpty();
        binding.buttonPlaceOrder.setEnabled(hasItems && selectedAddress != null);
    }

    private String buildItemMeta(CartModels.CartItemDto item) {
        StringBuilder builder = new StringBuilder();
        appendMetaPart(builder, item.brandName);
        appendMetaPart(builder, item.color);
        appendMetaPart(builder, item.size);
        appendMetaPart(builder, item.sku);
        return builder.length() > 0 ? builder.toString() : "Default option";
    }

    private void appendMetaPart(StringBuilder builder, @Nullable String value) {
        if (value == null || value.trim().isEmpty()) {
            return;
        }
        if (builder.length() > 0) {
            builder.append(" | ");
        }
        builder.append(value.trim());
    }

    private void addEmptyState(ViewGroup container, String message) {
        TextView textView = new TextView(requireContext());
        textView.setText(message);
        textView.setTextColor(ContextCompat.getColor(requireContext(), R.color.prm_text_muted));
        textView.setTextSize(13f);
        container.addView(textView);
    }

    private String safe(@Nullable String value, String fallback) {
        return value != null && !value.trim().isEmpty() ? value : fallback;
    }

    private int dp(int value) {
        float density = getResources().getDisplayMetrics().density;
        return Math.round(value * density);
    }

    private void showLoading(boolean isLoading) {
        binding.progressBar.setVisibility(isLoading ? View.VISIBLE : View.GONE);
        binding.buttonPlaceOrder.setEnabled(!isLoading && cart != null && cart.items != null && !cart.items.isEmpty() && selectedAddress != null);
        binding.buttonChangeAddress.setEnabled(!isLoading && !addresses.isEmpty());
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
