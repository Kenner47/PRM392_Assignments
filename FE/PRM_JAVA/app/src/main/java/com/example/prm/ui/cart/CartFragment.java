package com.example.prm.ui.cart;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.remote.dto.CartModels;
import com.example.prm.data.repository.CartRepository;
import com.example.prm.databinding.FragmentCartBinding;
import com.example.prm.databinding.ItemCartCardBinding;
import com.example.prm.utils.ResultCallback;

import java.text.NumberFormat;
import java.util.List;
import java.util.Locale;

public class CartFragment extends Fragment {

    private FragmentCartBinding binding;
    private final CartRepository cartRepository = new CartRepository();
    private final NumberFormat currencyFormat = NumberFormat.getCurrencyInstance(new Locale("vi", "VN"));

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentCartBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonCheckout.setOnClickListener(v -> Navigation.findNavController(v).navigate(R.id.checkoutFragment));
        binding.buttonClear.setOnClickListener(v ->
                cartRepository.clearCart(new ResultCallback<String>() {
                    @Override
                    public void onSuccess(String data) {
                        Toast.makeText(requireContext(), data, Toast.LENGTH_SHORT).show();
                        loadCart();
                    }

                    @Override
                    public void onError(String message) {
                        showError(message);
                    }
                })
        );

        loadCart();
    }

    private void loadCart() {
        showLoading(true);
        cartRepository.getCart(new ResultCallback<CartModels.CartDataDto>() {
            @Override
            public void onSuccess(CartModels.CartDataDto data) {
                showLoading(false);
                renderCart(data);
            }

            @Override
            public void onError(String message) {
                showLoading(false);
                showError(message);
            }
        });
    }

    private void renderCart(CartModels.CartDataDto cart) {
        binding.containerCart.removeAllViews();
        showError(null);
        if (cart == null || cart.items == null || cart.items.isEmpty()) {
            binding.textTotal.setText("Cart is empty.");
            return;
        }

        binding.textTotal.setText("Subtotal: " + currencyFormat.format(cart.subtotal) + " | Items: " + cart.totalItems);
        LayoutInflater inflater = LayoutInflater.from(requireContext());
        List<CartModels.CartItemDto> items = cart.items;
        for (CartModels.CartItemDto item : items) {
            ItemCartCardBinding itemBinding = ItemCartCardBinding.inflate(inflater, binding.containerCart, false);
            itemBinding.textName.setText(item.productName);
            itemBinding.textMeta.setText(item.brandName + " | " + item.size + " | " + item.color);
            itemBinding.textAmount.setText("Unit: " + currencyFormat.format(item.unitPrice) + " | Subtotal: "
                    + currencyFormat.format(item.subtotal));
            itemBinding.textQuantity.setText(String.valueOf(item.quantity));

            itemBinding.buttonMinus.setOnClickListener(v -> updateQuantity(item, Math.max(1, item.quantity - 1)));
            itemBinding.buttonPlus.setOnClickListener(v -> updateQuantity(item, item.quantity + 1));
            itemBinding.buttonRemove.setOnClickListener(v ->
                    cartRepository.removeFromCart(item.id, new ResultCallback<String>() {
                        @Override
                        public void onSuccess(String data) {
                            Toast.makeText(requireContext(), data, Toast.LENGTH_SHORT).show();
                            loadCart();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    })
            );

            binding.containerCart.addView(itemBinding.getRoot());
        }
    }

    private void updateQuantity(CartModels.CartItemDto item, int quantity) {
        cartRepository.updateCartItem(item.id, quantity, new ResultCallback<String>() {
            @Override
            public void onSuccess(String data) {
                loadCart();
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void showLoading(boolean isLoading) {
        binding.progressBar.setVisibility(isLoading ? View.VISIBLE : View.GONE);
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
