package com.example.prm.ui.admin;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.google.android.material.dialog.MaterialAlertDialogBuilder;
import com.example.prm.R;
import com.example.prm.data.remote.dto.CatalogModels;
import com.example.prm.data.remote.dto.ProductModels;
import com.example.prm.data.repository.BrandRepository;
import com.example.prm.data.repository.CategoryRepository;
import com.example.prm.data.repository.ProductRepository;
import com.example.prm.databinding.DialogVariantFormBinding;
import com.example.prm.databinding.FragmentAdminProductsBinding;
import com.example.prm.databinding.ItemActionCardBinding;
import com.example.prm.utils.ResultCallback;
import com.google.android.material.snackbar.Snackbar;

import java.text.NumberFormat;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class AdminProductsFragment extends Fragment {

    private FragmentAdminProductsBinding binding;
    private final ProductRepository productRepository = new ProductRepository();
    private final CategoryRepository categoryRepository = new CategoryRepository();
    private final BrandRepository brandRepository = new BrandRepository();
    private final NumberFormat currencyFormat = NumberFormat.getCurrencyInstance(new Locale("vi", "VN"));

    private final List<CatalogModels.CategoryDto> categories = new ArrayList<>();
    private final List<CatalogModels.BrandDto> brands = new ArrayList<>();
    private String editingProductId;
    private boolean editingActive = true;
    private ProductModels.ProductResp editingProduct;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentAdminProductsBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonSave.setOnClickListener(v -> saveProduct());
        binding.buttonClear.setOnClickListener(v -> resetForm());
        binding.buttonAddVariant.setOnClickListener(v -> showVariantDialog(null));

        resetForm();
        loadCategories();
        loadBrands();
        loadProducts();
    }

    private void loadCategories() {
        categoryRepository.getAllCategories(new ResultCallback<List<CatalogModels.CategoryDto>>() {
            @Override
            public void onSuccess(List<CatalogModels.CategoryDto> data) {
                categories.clear();
                if (data != null) {
                    categories.addAll(data);
                }
                List<String> labels = new ArrayList<>();
                for (CatalogModels.CategoryDto item : categories) {
                    labels.add(item.name);
                }
                ArrayAdapter<String> adapter = new ArrayAdapter<>(requireContext(), android.R.layout.simple_spinner_item, labels);
                adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                binding.spinnerCategory.setAdapter(adapter);

                if (editingProduct != null) {
                    setSpinnerSelection(categories, editingProduct.categoryId, true);
                }
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void loadBrands() {
        brandRepository.getAllBrands(new ResultCallback<List<CatalogModels.BrandDto>>() {
            @Override
            public void onSuccess(List<CatalogModels.BrandDto> data) {
                brands.clear();
                if (data != null) {
                    brands.addAll(data);
                }
                List<String> labels = new ArrayList<>();
                for (CatalogModels.BrandDto item : brands) {
                    labels.add(item.name);
                }
                ArrayAdapter<String> adapter = new ArrayAdapter<>(requireContext(), android.R.layout.simple_spinner_item, labels);
                adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                binding.spinnerBrand.setAdapter(adapter);

                if (editingProduct != null) {
                    setSpinnerSelection(brands, editingProduct.brandId, false);
                }
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void loadProducts() {
        productRepository.getProducts(1, 100, null, null, null, null, true, new ResultCallback<ProductModels.ProductListResponse>() {
            @Override
            public void onSuccess(ProductModels.ProductListResponse data) {
                renderProducts(data != null ? data.products : null);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void loadProductForEditing(String productId) {
        productRepository.getProductById(productId, new ResultCallback<ProductModels.ProductResp>() {
            @Override
            public void onSuccess(ProductModels.ProductResp data) {
                if (data == null) {
                    showError("Product not found.");
                    return;
                }
                fillForm(data);
                binding.variantSection.setVisibility(View.VISIBLE);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void renderProducts(List<ProductModels.ProductResp> products) {
        binding.containerProducts.removeAllViews();
        if (products == null) {
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (ProductModels.ProductResp product : products) {
            ItemActionCardBinding itemBinding = ItemActionCardBinding.inflate(inflater, binding.containerProducts, false);
            itemBinding.textTitle.setText(product.productName + (product.isActive ? "" : " (Inactive)"));
            itemBinding.textSubtitle.setText(buildProductSummary(product));

            itemBinding.buttonPrimary.setText("Edit");
            itemBinding.buttonPrimary.setOnClickListener(v -> loadProductForEditing(product.id));

            itemBinding.buttonSecondary.setVisibility(View.VISIBLE);
            itemBinding.buttonSecondary.setText("Variants");
            itemBinding.buttonSecondary.setOnClickListener(v -> loadProductForEditing(product.id));

            itemBinding.buttonTertiary.setVisibility(View.VISIBLE);
            itemBinding.buttonTertiary.setText("Delete");
            itemBinding.buttonTertiary.setOnClickListener(v ->
                    productRepository.deleteProduct(product.id, new ResultCallback<Boolean>() {
                        @Override
                        public void onSuccess(Boolean data) {
                            showSuccessMessage("Product deleted successfully");
                            if (product.id != null && product.id.equals(editingProductId)) {
                                resetForm();
                            }
                            loadProducts();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    })
            );
            binding.containerProducts.addView(itemBinding.getRoot());
        }
    }

    private void saveProduct() {
        String categoryId = categories.isEmpty() ? "" : categories.get(binding.spinnerCategory.getSelectedItemPosition()).id;
        String brandId = brands.isEmpty() ? "" : brands.get(binding.spinnerBrand.getSelectedItemPosition()).id;
        String name = textOf(binding.editName);
        String description = textOf(binding.editDescription);
        double price = parseDouble(textOf(binding.editPrice));
        String slug = textOf(binding.editSlug);
        String imageUrls = textOf(binding.editImageUrl);

        if (name.isEmpty()) {
            binding.editName.setError("Name is required");
            return;
        }

        ResultCallback<ProductModels.ProductResp> callback = new ResultCallback<ProductModels.ProductResp>() {
            @Override
            public void onSuccess(ProductModels.ProductResp data) {
                showSuccessMessage(editingProductId == null ? "Product created successfully" : "Product updated successfully");
                loadProducts();
                if (data != null && data.id != null) {
                    loadProductForEditing(data.id);
                }
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        };

        if (editingProductId == null) {
            productRepository.createProduct(categoryId, brandId, name, slug, description, price, imageUrls, callback);
        } else {
            productRepository.updateProduct(editingProductId, categoryId, brandId, name, slug, description, price, editingActive, imageUrls, callback);
        }
    }

    private void fillForm(ProductModels.ProductResp product) {
        editingProductId = product.id;
        editingActive = product.isActive;
        editingProduct = product;
        binding.textEditorTitle.setText("Edit Product");
        binding.textEditorSubtitle.setText("Update product details, then manage variants for " + product.productName + ".");
        binding.editName.setText(product.productName);
        binding.editDescription.setText(product.description);
        binding.editPrice.setText(String.valueOf(product.basePrice));
        binding.editSlug.setText(product.slug);
        binding.editImageUrl.setText(joinImageUrls(product.images));
        setSpinnerSelection(categories, product.categoryId, true);
        setSpinnerSelection(brands, product.brandId, false);
        binding.buttonSave.setText("Update");
        binding.buttonClear.setText("New Product");
        renderVariants(product);
    }

    private void renderVariants(ProductModels.ProductResp product) {
        binding.variantSection.setVisibility(View.VISIBLE);
        binding.containerVariants.removeAllViews();

        if (product == null || product.id == null) {
            binding.textVariantHint.setText("Select or create a product first to manage its variants.");
            return;
        }

        binding.textVariantHint.setText("Managing variants for " + product.productName + ".");

        if (product.variants == null || product.variants.isEmpty()) {
            binding.textVariantHint.append("\nNo variants yet. Add the first variant for this product.");
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (ProductModels.ProductVariantResp variant : product.variants) {
            ItemActionCardBinding itemBinding = ItemActionCardBinding.inflate(inflater, binding.containerVariants, false);
            itemBinding.textTitle.setText(variant.sku + (variant.isActive ? "" : " (Inactive)"));
            itemBinding.textSubtitle.setText(buildVariantSummary(variant));

            itemBinding.buttonPrimary.setText("Edit");
            itemBinding.buttonPrimary.setOnClickListener(v -> showVariantDialog(variant));

            itemBinding.buttonSecondary.setVisibility(View.VISIBLE);
            itemBinding.buttonSecondary.setText(variant.isActive ? "Disable" : "Enable");
            itemBinding.buttonSecondary.setOnClickListener(v ->
                    productRepository.updateVariant(
                            variant.id,
                            variant.size,
                            variant.color,
                            variant.stockQuantity,
                            variant.priceAdjustment,
                            !variant.isActive,
                            new ResultCallback<ProductModels.ProductVariantResp>() {
                                @Override
                                public void onSuccess(ProductModels.ProductVariantResp data) {
                                    showSuccessMessage("Variant status updated");
                                    reloadEditingProduct();
                                }

                                @Override
                                public void onError(String message) {
                                    showError(message);
                                }
                            }
                    )
            );

            itemBinding.buttonTertiary.setVisibility(View.GONE);
            binding.containerVariants.addView(itemBinding.getRoot());
        }
    }

    private void showVariantDialog(@Nullable ProductModels.ProductVariantResp variant) {
        if (editingProductId == null || editingProductId.trim().isEmpty()) {
            showError("Save or select a product first.");
            return;
        }

        DialogVariantFormBinding dialogBinding = DialogVariantFormBinding.inflate(getLayoutInflater());
        boolean isEdit = variant != null;

        if (isEdit) {
            dialogBinding.layoutSku.setVisibility(View.GONE);
            dialogBinding.textSkuValue.setVisibility(View.VISIBLE);
            dialogBinding.textSkuValue.setText("SKU: " + variant.sku);
            dialogBinding.editSize.setText(variant.size);
            dialogBinding.editColor.setText(variant.color);
            dialogBinding.editWeight.setText(variant.weight);
            dialogBinding.editGripSize.setText(variant.gripSize);
            dialogBinding.editStringTension.setText(variant.stringTension);
            dialogBinding.editStock.setText(String.valueOf(variant.stockQuantity));
            dialogBinding.editPriceAdjustment.setText(String.valueOf(variant.priceAdjustment));
            dialogBinding.checkboxActive.setChecked(variant.isActive);

            dialogBinding.editWeight.setEnabled(false);
            dialogBinding.editGripSize.setEnabled(false);
            dialogBinding.editStringTension.setEnabled(false);
        } else {
            dialogBinding.checkboxActive.setChecked(true);
        }

        MaterialAlertDialogBuilder builder = new MaterialAlertDialogBuilder(requireContext())
                .setTitle(isEdit ? "Edit Variant" : "Add Variant")
                .setView(dialogBinding.getRoot())
                .setNegativeButton("Cancel", (dialog, which) -> dialog.dismiss())
                .setPositiveButton("Save", null);

        androidx.appcompat.app.AlertDialog dialog = builder.create();
        dialog.setOnShowListener(dialogInterface -> dialog.getButton(androidx.appcompat.app.AlertDialog.BUTTON_POSITIVE)
                .setOnClickListener(v -> {
                    String sku = textOf(dialogBinding.editSku);
                    String size = textOf(dialogBinding.editSize);
                    String color = textOf(dialogBinding.editColor);
                    String weight = textOf(dialogBinding.editWeight);
                    String gripSize = textOf(dialogBinding.editGripSize);
                    String stringTension = textOf(dialogBinding.editStringTension);
                    int stock = parseInt(textOf(dialogBinding.editStock));
                    double priceAdjustment = parseDouble(textOf(dialogBinding.editPriceAdjustment));

                    if (!isEdit && sku.isEmpty()) {
                        dialogBinding.editSku.setError("SKU is required");
                        return;
                    }

                    ResultCallback<ProductModels.ProductVariantResp> callback = new ResultCallback<ProductModels.ProductVariantResp>() {
                        @Override
                        public void onSuccess(ProductModels.ProductVariantResp data) {
                            showSuccessMessage(isEdit ? "Variant updated" : "Variant added");
                            dialog.dismiss();
                            reloadEditingProduct();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    };

                    if (isEdit) {
                        productRepository.updateVariant(
                                variant.id,
                                size,
                                color,
                                stock,
                                priceAdjustment,
                                dialogBinding.checkboxActive.isChecked(),
                                callback
                        );
                    } else {
                        productRepository.addVariant(
                                editingProductId,
                                sku,
                                size,
                                color,
                                weight,
                                gripSize,
                                stringTension,
                                stock,
                                priceAdjustment,
                                callback
                        );
                    }
                }));
        dialog.show();
    }

    private void reloadEditingProduct() {
        if (editingProductId == null) {
            return;
        }
        loadProductForEditing(editingProductId);
        loadProducts();
    }

    private String buildProductSummary(ProductModels.ProductResp product) {
        int imageCount = product.images != null ? product.images.size() : 0;
        int variantCount = product.variants != null ? product.variants.size() : 0;
        return product.brandName + " | " + product.categoryName + "\n"
                + currencyFormat.format(product.basePrice) + " | Images: " + imageCount + " | Variants: " + variantCount;
    }

    private String buildVariantSummary(ProductModels.ProductVariantResp variant) {
        List<String> props = new ArrayList<>();
        if (variant.size != null && !variant.size.trim().isEmpty()) {
            props.add("Size " + variant.size);
        }
        if (variant.color != null && !variant.color.trim().isEmpty()) {
            props.add("Color " + variant.color);
        }
        if (variant.weight != null && !variant.weight.trim().isEmpty()) {
            props.add("Weight " + variant.weight);
        }
        String firstLine = props.isEmpty() ? "Default option" : joinWithSeparator(props, " | ");
        return firstLine + "\nStock: " + variant.stockQuantity
                + " | Price Adj: " + currencyFormat.format(variant.priceAdjustment);
    }

    private String joinImageUrls(List<ProductModels.ProductImageResp> images) {
        if (images == null || images.isEmpty()) {
            return "";
        }

        List<String> urls = new ArrayList<>();
        for (ProductModels.ProductImageResp image : images) {
            if (image != null && image.imageUrl != null && !image.imageUrl.trim().isEmpty()) {
                urls.add(image.imageUrl.trim());
            }
        }
        return joinWithSeparator(urls, "\n");
    }

    private String joinWithSeparator(List<String> values, String separator) {
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < values.size(); i++) {
            if (i > 0) {
                builder.append(separator);
            }
            builder.append(values.get(i));
        }
        return builder.toString();
    }

    private void setSpinnerSelection(List<?> items, String id, boolean isCategory) {
        for (int i = 0; i < items.size(); i++) {
            String itemId = isCategory ? ((CatalogModels.CategoryDto) items.get(i)).id : ((CatalogModels.BrandDto) items.get(i)).id;
            if (itemId != null && itemId.equals(id)) {
                if (isCategory) {
                    binding.spinnerCategory.setSelection(i);
                } else {
                    binding.spinnerBrand.setSelection(i);
                }
                break;
            }
        }
    }

    private void resetForm() {
        editingProductId = null;
        editingActive = true;
        editingProduct = null;
        binding.textEditorTitle.setText("Add New Product");
        binding.textEditorSubtitle.setText("Create a new product first, then manage its SKU variants.");
        binding.editName.setText("");
        binding.editDescription.setText("");
        binding.editPrice.setText("");
        binding.editSlug.setText("");
        binding.editImageUrl.setText("");
        binding.buttonSave.setText("Create Product");
        binding.buttonClear.setText("Start Fresh");
        binding.spinnerCategory.setSelection(0);
        binding.spinnerBrand.setSelection(0);
        resetVariantSection();
        showError(null);
    }

    private void resetVariantSection() {
        binding.variantSection.setVisibility(View.GONE);
        binding.containerVariants.removeAllViews();
        binding.textVariantHint.setText("Select or create a product first to manage its variants.");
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

    private void showSuccessMessage(String message) {
        Snackbar.make(binding.getRoot(), message, Snackbar.LENGTH_LONG)
                .setBackgroundTint(getResources().getColor(R.color.prm_success))
                .setTextColor(getResources().getColor(R.color.white))
                .show();
    }

    private void showError(String message) {
        if (message != null && !message.trim().isEmpty()) {
            Snackbar.make(binding.getRoot(), message, Snackbar.LENGTH_LONG)
                    .setBackgroundTint(getResources().getColor(R.color.prm_danger))
                    .setTextColor(getResources().getColor(R.color.white))
                    .show();
        }
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        binding = null;
    }
}
