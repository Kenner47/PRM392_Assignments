package com.example.prm.ui.products;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.remote.dto.ProductModels;
import com.example.prm.data.repository.CartRepository;
import com.example.prm.data.repository.ProductRepository;
import com.example.prm.databinding.FragmentProductDetailBinding;
import com.example.prm.utils.ResultCallback;
import com.google.android.material.card.MaterialCardView;
import com.squareup.picasso.Picasso;

import java.util.List;
import java.util.Locale;

public class ProductDetailFragment extends Fragment {

    private FragmentProductDetailBinding binding;
    private final ProductRepository productRepository = new ProductRepository();
    private final CartRepository cartRepository = new CartRepository();

    private ProductModels.ProductResp product;
    private ProductModels.ProductVariantResp selectedVariant;
    private int quantity = 1;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentProductDetailBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        String productId = getArguments() != null ? getArguments().getString("productId") : null;
        if (productId == null || productId.trim().isEmpty()) {
            showError("Missing product id.");
            return;
        }

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonCart.setOnClickListener(v -> Navigation.findNavController(v).navigate(R.id.cartFragment));
        binding.buttonQuantityMinus.setOnClickListener(v -> {
            if (quantity > 1) {
                quantity--;
                updateQuantityUi();
            }
        });
        binding.buttonQuantityPlus.setOnClickListener(v -> {
            quantity++;
            updateQuantityUi();
        });
        binding.buttonAddToCart.setOnClickListener(v -> addSelectedVariantToCart());
        updateQuantityUi();
        loadProduct(productId);
    }

    private void loadProduct(String productId) {
        showLoading(true);
        productRepository.getProductById(productId, new ResultCallback<ProductModels.ProductResp>() {
            @Override
            public void onSuccess(ProductModels.ProductResp data) {
                showLoading(false);
                product = data;
                selectedVariant = null;
                quantity = 1;
                bindProduct(data);
            }

            @Override
            public void onError(String message) {
                showLoading(false);
                showError(message);
            }
        });
    }

    private void bindProduct(ProductModels.ProductResp data) {
        if (data == null) {
            showError("Product not found.");
            return;
        }

        binding.textName.setText(data.productName);
        binding.textBrandCategory.setText(data.brandName + " | " + data.categoryName);
        binding.textDescription.setText(data.description != null ? data.description : "No description.");
        showError(null);
        renderImages(data.images);
        renderVariants(data.variants);
        updateQuantityUi();
        updateSelectedVariantUi();
    }

    private void renderImages(@Nullable List<ProductModels.ProductImageResp> images) {
        binding.containerImages.removeAllViews();
        if (images == null || images.isEmpty()) {
            addImageCard(null);
            return;
        }

        for (ProductModels.ProductImageResp image : images) {
            if (image != null) {
                addImageCard(image.imageUrl);
            }
        }
    }

    private void addImageCard(@Nullable String imageUrl) {
        MaterialCardView cardView = new MaterialCardView(requireContext());
        LinearLayout.LayoutParams cardParams = new LinearLayout.LayoutParams(dp(250), dp(260));
        cardParams.setMarginEnd(dp(12));
        cardView.setLayoutParams(cardParams);
        cardView.setRadius(dp(18));
        cardView.setCardBackgroundColor(ContextCompat.getColor(requireContext(), R.color.white));
        cardView.setStrokeColor(ContextCompat.getColor(requireContext(), R.color.prm_card_stroke));
        cardView.setStrokeWidth(dp(1));

        ImageView imageView = new ImageView(requireContext());
        imageView.setLayoutParams(new ViewGroup.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT,
                ViewGroup.LayoutParams.MATCH_PARENT
        ));
        imageView.setScaleType(ImageView.ScaleType.CENTER_CROP);
        imageView.setBackgroundColor(ContextCompat.getColor(requireContext(), R.color.prm_surface_alt));

        if (imageUrl != null && !imageUrl.trim().isEmpty()) {
            Picasso.get()
                    .load(imageUrl)
                    .placeholder(R.drawable.bg_card_muted)
                    .error(android.R.drawable.ic_menu_gallery)
                    .into(imageView);
        } else {
            imageView.setImageResource(android.R.drawable.ic_menu_gallery);
        }

        cardView.addView(imageView);
        binding.containerImages.addView(cardView);
    }

    private void renderVariants(@Nullable List<ProductModels.ProductVariantResp> variants) {
        binding.containerVariants.removeAllViews();
        if (variants == null || variants.isEmpty()) {
            binding.textVariantMeta.setText("This product does not have an active variant yet.");
            return;
        }

        boolean hasActiveVariant = false;
        for (ProductModels.ProductVariantResp variant : variants) {
            if (variant == null || !variant.isActive) {
                continue;
            }
            hasActiveVariant = true;
            TextView chip = new TextView(requireContext());
            LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.WRAP_CONTENT,
                    ViewGroup.LayoutParams.WRAP_CONTENT
            );
            params.setMarginEnd(dp(10));
            chip.setLayoutParams(params);
            chip.setPadding(dp(16), dp(10), dp(16), dp(10));
            chip.setText(buildVariantTitle(variant));
            chip.setTextSize(13f);
            chip.setTypeface(chip.getTypeface(), android.graphics.Typeface.BOLD);

            boolean selected = selectedVariant != null
                    && selectedVariant.id != null
                    && selectedVariant.id.equals(variant.id);
            chip.setBackgroundResource(selected ? R.drawable.bg_chip_selected : R.drawable.bg_chip_unselected);
            chip.setTextColor(ContextCompat.getColor(requireContext(), selected ? R.color.white : R.color.prm_primary));
            chip.setOnClickListener(v -> {
                selectedVariant = variant;
                renderVariants(product != null ? product.variants : null);
                updateSelectedVariantUi();
            });
            binding.containerVariants.addView(chip);
        }

        if (!hasActiveVariant) {
            binding.textVariantMeta.setText("This product does not have an active variant yet.");
        }
    }

    private void updateSelectedVariantUi() {
        double currentPrice = selectedVariant != null
                ? selectedVariant.finalPrice
                : (product != null ? product.basePrice : 0.0);
        boolean hasActiveVariant = hasAnyActiveVariant();

        binding.textPriceCurrent.setText(formatCompactCurrency(currentPrice));
        binding.textPriceOld.setText(formatCompactCurrency(currentPrice * 1.25));
        binding.textPriceOld.setPaintFlags(binding.textPriceOld.getPaintFlags() | android.graphics.Paint.STRIKE_THRU_TEXT_FLAG);

        if (selectedVariant != null) {
            binding.textVariantMeta.setText(
                    "SKU: " + safeValue(selectedVariant.sku)
                            + " | Stock: " + selectedVariant.stockQuantity
                            + " | Price: " + formatCompactCurrency(selectedVariant.finalPrice)
            );
            binding.buttonAddToCart.setEnabled(true);
            binding.buttonAddToCart.setText("Add " + formatCompactCurrency(currentPrice * quantity));
        } else if (!hasActiveVariant) {
            binding.textVariantMeta.setText("This product does not have an active variant yet.");
            binding.buttonAddToCart.setEnabled(false);
            binding.buttonAddToCart.setText("Unavailable");
        } else {
            binding.textVariantMeta.setText("Select a variant to continue.");
            binding.buttonAddToCart.setEnabled(false);
            binding.buttonAddToCart.setText("Select Option");
        }
    }

    private void updateQuantityUi() {
        binding.textQuantity.setText(String.valueOf(quantity));
        binding.buttonQuantityMinus.setEnabled(quantity > 1);
        updateSelectedVariantUi();
    }

    private void addSelectedVariantToCart() {
        if (selectedVariant == null) {
            Toast.makeText(requireContext(), "Please select an option first.", Toast.LENGTH_SHORT).show();
            return;
        }

        cartRepository.addToCart(selectedVariant.id, quantity, new ResultCallback<String>() {
            @Override
            public void onSuccess(String data) {
                Toast.makeText(requireContext(), data, Toast.LENGTH_SHORT).show();
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private String buildVariantTitle(ProductModels.ProductVariantResp variant) {
        StringBuilder builder = new StringBuilder();
        appendPart(builder, variant.color);
        appendPart(builder, variant.size);
        appendPart(builder, variant.weight);
        if (builder.length() == 0) {
            builder.append(variant.sku != null && !variant.sku.trim().isEmpty() ? variant.sku : "Default Option");
        }
        return builder.toString();
    }

    private void appendPart(StringBuilder builder, @Nullable String value) {
        if (value == null || value.trim().isEmpty()) {
            return;
        }
        if (builder.length() > 0) {
            builder.append(" - ");
        }
        builder.append(value.trim());
    }

    private String safeValue(@Nullable String value) {
        return value != null && !value.trim().isEmpty() ? value : "N/A";
    }

    private boolean hasAnyActiveVariant() {
        if (product == null || product.variants == null) {
            return false;
        }
        for (ProductModels.ProductVariantResp variant : product.variants) {
            if (variant != null && variant.isActive) {
                return true;
            }
        }
        return false;
    }

    private String formatCompactCurrency(double value) {
        return String.format(new Locale("vi", "VN"), "%,.0f VND", value);
    }

    private int dp(int value) {
        float density = getResources().getDisplayMetrics().density;
        return Math.round(value * density);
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
