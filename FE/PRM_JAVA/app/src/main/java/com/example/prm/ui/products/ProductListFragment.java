package com.example.prm.ui.products;

import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.text.Editable;
import android.text.TextWatcher;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.PopupMenu;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.remote.dto.CatalogModels;
import com.example.prm.data.remote.dto.ProductModels;
import com.example.prm.data.repository.CategoryRepository;
import com.example.prm.data.repository.ProductRepository;
import com.example.prm.databinding.FragmentProductsBinding;
import com.example.prm.databinding.ItemProductShowcaseCardBinding;
import com.example.prm.utils.ResultCallback;
import com.squareup.picasso.Picasso;

import java.text.NumberFormat;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;
import java.util.List;
import java.util.Locale;

public class ProductListFragment extends Fragment {

    private FragmentProductsBinding binding;
    private final ProductRepository productRepository = new ProductRepository();
    private final CategoryRepository categoryRepository = new CategoryRepository();
    private final NumberFormat currencyFormat = NumberFormat.getCurrencyInstance(new Locale("vi", "VN"));
    private final Handler searchHandler = new Handler(Looper.getMainLooper());

    private final List<ProductModels.ProductResp> currentProducts = new ArrayList<>();
    private String selectedCategoryId;
    private String selectedSortKey = "popular";
    private Runnable pendingSearchRunnable;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentProductsBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        if (getArguments() != null) {
            selectedCategoryId = getArguments().getString("selectedCategoryId");
        }

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonFilter.setOnClickListener(this::showSortMenu);
        binding.cardSort.setOnClickListener(this::showSortMenu);
        binding.editSearch.addTextChangedListener(new TextWatcher() {
            @Override
            public void beforeTextChanged(CharSequence s, int start, int count, int after) {
            }

            @Override
            public void onTextChanged(CharSequence s, int start, int before, int count) {
            }

            @Override
            public void afterTextChanged(Editable editable) {
                scheduleSearch();
            }
        });

        updateSortLabel();
        loadCategories();
        loadProducts();
    }

    private void loadCategories() {
        categoryRepository.getAllCategories(new ResultCallback<List<CatalogModels.CategoryDto>>() {
            @Override
            public void onSuccess(List<CatalogModels.CategoryDto> data) {
                renderCategoryChips(data);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void renderCategoryChips(@Nullable List<CatalogModels.CategoryDto> categories) {
        binding.containerCategories.removeAllViews();

        TextView allChip = buildCategoryChip("All", selectedCategoryId == null);
        allChip.setOnClickListener(v -> {
            selectedCategoryId = null;
            renderCategoryChips(categories);
            loadProducts();
        });
        binding.containerCategories.addView(allChip);

        if (categories == null) {
            return;
        }

        int maxCategories = Math.min(categories.size(), 5);
        for (int index = 0; index < maxCategories; index++) {
            CatalogModels.CategoryDto category = categories.get(index);
            boolean isSelected = category.id != null && category.id.equals(selectedCategoryId);
            TextView chip = buildCategoryChip(category.name, isSelected);
            chip.setOnClickListener(v -> {
                selectedCategoryId = category.id;
                renderCategoryChips(categories);
                loadProducts();
            });
            binding.containerCategories.addView(chip);
        }
    }

    private TextView buildCategoryChip(String label, boolean isSelected) {
        TextView chip = new TextView(requireContext());
        chip.setText(label);
        chip.setTextSize(13f);
        chip.setTypeface(chip.getTypeface(), android.graphics.Typeface.BOLD);
        chip.setPadding(dp(16), dp(10), dp(16), dp(10));
        chip.setBackgroundResource(isSelected ? R.drawable.bg_chip_selected : R.drawable.bg_chip_unselected);
        chip.setTextColor(ContextCompat.getColor(requireContext(), isSelected ? R.color.white : R.color.prm_primary));
        LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT,
                ViewGroup.LayoutParams.WRAP_CONTENT
        );
        layoutParams.setMarginEnd(dp(10));
        chip.setLayoutParams(layoutParams);
        return chip;
    }

    private void loadProducts() {
        showLoading(true);
        productRepository.getProducts(
                1,
                20,
                textOf(binding.editSearch),
                selectedCategoryId,
                null,
                null,
                true,
                new ResultCallback<ProductModels.ProductListResponse>() {
                    @Override
                    public void onSuccess(ProductModels.ProductListResponse data) {
                        showLoading(false);
                        showError(null);
                        currentProducts.clear();
                        if (data != null && data.products != null) {
                            currentProducts.addAll(data.products);
                        }
                        renderProducts(applySort(currentProducts));
                    }

                    @Override
                    public void onError(String message) {
                        showLoading(false);
                        showError(message);
                    }
                }
        );
    }

    private List<ProductModels.ProductResp> applySort(List<ProductModels.ProductResp> products) {
        List<ProductModels.ProductResp> sorted = new ArrayList<>(products);
        switch (selectedSortKey) {
            case "newest":
                Collections.sort(sorted, (left, right) -> safeString(right.createdAt).compareTo(safeString(left.createdAt)));
                break;
            case "price_low":
                sorted.sort(Comparator.comparingDouble(product -> product.basePrice));
                break;
            case "price_high":
                sorted.sort((left, right) -> Double.compare(right.basePrice, left.basePrice));
                break;
            default:
                break;
        }
        return sorted;
    }

    private void renderProducts(List<ProductModels.ProductResp> products) {
        binding.containerProducts.removeAllViews();
        if (products == null || products.isEmpty()) {
            showError("No products found.");
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (int index = 0; index < products.size(); index += 2) {
            LinearLayout row = new LinearLayout(requireContext());
            row.setOrientation(LinearLayout.HORIZONTAL);
            LinearLayout.LayoutParams rowParams = new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.MATCH_PARENT,
                    ViewGroup.LayoutParams.WRAP_CONTENT
            );
            rowParams.bottomMargin = dp(12);
            row.setLayoutParams(rowParams);

            ItemProductShowcaseCardBinding leftBinding = bindProductCard(inflater, row, products.get(index));
            row.addView(leftBinding.getRoot(), buildWeightedLayoutParams(true));

            if (index + 1 < products.size()) {
                ItemProductShowcaseCardBinding rightBinding = bindProductCard(inflater, row, products.get(index + 1));
                row.addView(rightBinding.getRoot(), buildWeightedLayoutParams(false));
            } else {
                View spacer = new View(requireContext());
                row.addView(spacer, buildWeightedLayoutParams(false));
            }

            binding.containerProducts.addView(row);
        }
    }

    private ItemProductShowcaseCardBinding bindProductCard(LayoutInflater inflater, ViewGroup parent,
                                                           ProductModels.ProductResp product) {
        ItemProductShowcaseCardBinding itemBinding = ItemProductShowcaseCardBinding.inflate(inflater, parent, false);
        itemBinding.textName.setText(product.productName);
        itemBinding.textMeta.setText(product.brandName + " | " + product.categoryName);
        itemBinding.textPriceCurrent.setText(currencyFormat.format(product.basePrice));
        itemBinding.textPriceOld.setText(currencyFormat.format(product.basePrice * 1.25));
        itemBinding.textPriceOld.setPaintFlags(itemBinding.textPriceOld.getPaintFlags() | android.graphics.Paint.STRIKE_THRU_TEXT_FLAG);
        itemBinding.buttonQuickAction.setVisibility(View.GONE);

        String imageUrl = firstImageUrl(product);
        if (imageUrl != null && !imageUrl.trim().isEmpty()) {
            Picasso.get()
                    .load(imageUrl)
                    .placeholder(R.drawable.bg_card_muted)
                    .error(android.R.drawable.ic_menu_gallery)
                    .into(itemBinding.imageProduct);
        } else {
            itemBinding.imageProduct.setImageResource(android.R.drawable.ic_menu_gallery);
            itemBinding.imageProduct.setBackgroundResource(R.drawable.bg_card_muted);
        }

        itemBinding.getRoot().setOnClickListener(v -> openProductDetail(product.id));
        return itemBinding;
    }

    private void openProductDetail(String productId) {
        Bundle bundle = new Bundle();
        bundle.putString("productId", productId);
        Navigation.findNavController(requireView()).navigate(R.id.productDetailFragment, bundle);
    }

    private String firstImageUrl(ProductModels.ProductResp product) {
        if (product == null || product.images == null || product.images.isEmpty() || product.images.get(0) == null) {
            return null;
        }
        return product.images.get(0).imageUrl;
    }

    private void showSortMenu(View anchor) {
        PopupMenu popupMenu = new PopupMenu(requireContext(), anchor);
        popupMenu.getMenu().add(0, 1, 0, "Popular");
        popupMenu.getMenu().add(0, 2, 1, "Newest");
        popupMenu.getMenu().add(0, 3, 2, "Price: Low to High");
        popupMenu.getMenu().add(0, 4, 3, "Price: High to Low");
        popupMenu.setOnMenuItemClickListener(item -> {
            switch (item.getItemId()) {
                case 2:
                    selectSort("newest");
                    return true;
                case 3:
                    selectSort("price_low");
                    return true;
                case 4:
                    selectSort("price_high");
                    return true;
                default:
                    selectSort("popular");
                    return true;
            }
        });
        popupMenu.show();
    }

    private void selectSort(String sortKey) {
        selectedSortKey = sortKey;
        updateSortLabel();
        renderProducts(applySort(currentProducts));
    }

    private void updateSortLabel() {
        String label;
        switch (selectedSortKey) {
            case "newest":
                label = "Newest";
                break;
            case "price_low":
                label = "Price: Low to High";
                break;
            case "price_high":
                label = "Price: High to Low";
                break;
            default:
                label = "Popular";
                break;
        }
        binding.textSortValue.setText(label);
    }

    private void scheduleSearch() {
        if (pendingSearchRunnable != null) {
            searchHandler.removeCallbacks(pendingSearchRunnable);
        }
        pendingSearchRunnable = this::loadProducts;
        searchHandler.postDelayed(pendingSearchRunnable, 350);
    }

    private LinearLayout.LayoutParams buildWeightedLayoutParams(boolean addEndMargin) {
        LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WRAP_CONTENT, 1f);
        if (addEndMargin) {
            layoutParams.setMarginEnd(dp(12));
        }
        return layoutParams;
    }

    private void showLoading(boolean isLoading) {
        binding.progressBar.setVisibility(isLoading ? View.VISIBLE : View.GONE);
    }

    private void showError(String message) {
        boolean visible = message != null && !message.trim().isEmpty();
        binding.textError.setVisibility(visible ? View.VISIBLE : View.GONE);
        binding.textError.setText(visible ? message : "");
    }

    private String textOf(com.google.android.material.textfield.TextInputEditText editText) {
        return editText.getText() != null ? editText.getText().toString().trim() : null;
    }

    private String safeString(String value) {
        return value != null ? value : "";
    }

    private int dp(int value) {
        float density = getResources().getDisplayMetrics().density;
        return Math.round(value * density);
    }

    @Override
    public void onDestroyView() {
        if (pendingSearchRunnable != null) {
            searchHandler.removeCallbacks(pendingSearchRunnable);
        }
        super.onDestroyView();
        binding = null;
    }
}
