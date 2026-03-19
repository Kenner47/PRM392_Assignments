package com.example.prm.ui.home;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.remote.dto.CatalogModels;
import com.example.prm.data.remote.dto.ProductModels;
import com.example.prm.data.repository.CartRepository;
import com.example.prm.data.repository.CategoryRepository;
import com.example.prm.data.repository.ProductRepository;
import com.example.prm.data.session.SessionManager;
import com.example.prm.databinding.FragmentHomeBinding;
import com.example.prm.databinding.ItemHomePromoBannerBinding;
import com.example.prm.databinding.ItemProductShowcaseCardBinding;
import com.example.prm.utils.ResultCallback;
import com.squareup.picasso.Picasso;

import org.osmdroid.config.Configuration;
import org.osmdroid.tileprovider.tilesource.TileSourceFactory;
import org.osmdroid.util.GeoPoint;
import org.osmdroid.views.MapView;
import org.osmdroid.views.overlay.Marker;

import java.text.NumberFormat;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class HomeFragment extends Fragment {

    private FragmentHomeBinding binding;
    private final ProductRepository productRepository = new ProductRepository();
    private final CategoryRepository categoryRepository = new CategoryRepository();
    private final CartRepository cartRepository = new CartRepository();
    private final NumberFormat currencyFormat = NumberFormat.getCurrencyInstance(new Locale("vi", "VN"));

    private MapView mapView;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentHomeBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        SessionManager sessionManager = new SessionManager(requireContext());
        String userName = sessionManager.getName();

        if (sessionManager.isAdmin()) {
            Navigation.findNavController(view).navigate(R.id.adminDashboardFragment);
            return;
        }

        if (userName != null && !userName.trim().isEmpty()) {
            binding.textWelcome.setText("Xin chao, " + userName);
        } else {
            binding.textWelcome.setText("Welcome back");
        }
        binding.textHeaderSubtitle.setText(getString(R.string.home_subtitle));

        binding.cardSearch.setOnClickListener(v -> openProducts(null));
        binding.buttonProducts.setOnClickListener(v -> openProducts(null));
        binding.cardViewAllProducts.setOnClickListener(v -> openProducts(null));
        binding.textViewAllCategories.setOnClickListener(v -> openProducts(null));
        binding.textSeeMoreProducts.setOnClickListener(v -> openProducts(null));

        binding.buttonCart.setOnClickListener(v ->
                Navigation.findNavController(v).navigate(R.id.cartFragment)
        );

        binding.buttonProfile.setOnClickListener(v ->
                Navigation.findNavController(v).navigate(R.id.profileFragment)
        );

        binding.cardAdminEntry.setVisibility(View.GONE);
        binding.buttonAdmin.setOnClickListener(v ->
                Navigation.findNavController(v).navigate(R.id.adminDashboardFragment)
        );

        binding.buttonLogout.setOnClickListener(v -> {
            sessionManager.logout();
            Navigation.findNavController(v).navigate(R.id.action_homeFragment_to_loginFragment);
        });

        renderPromoBanners();
        loadCategories();
        loadFeaturedProducts();
        initMap();
    }

    private void renderPromoBanners() {
        binding.containerBanners.removeAllViews();

        List<PromoBanner> banners = new ArrayList<>();
        banners.add(new PromoBanner("Save 25%", "Pro rackets for tournament players", "Yonex Week", R.drawable.bg_banner_one));
        banners.add(new PromoBanner("Speed Collection", "Shoes, grips and bags with daily deals", "New Drop", R.drawable.bg_banner_two));
        banners.add(new PromoBanner("Student Combo", "Starter kits for clubs and school teams", "Bundle Offer", R.drawable.bg_banner_three));

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (PromoBanner banner : banners) {
            ItemHomePromoBannerBinding itemBinding = ItemHomePromoBannerBinding.inflate(inflater, binding.containerBanners, false);
            itemBinding.bannerBackground.setBackgroundResource(banner.backgroundResId);
            itemBinding.textOfferLabel.setText(banner.label);
            itemBinding.textBannerTitle.setText(banner.title);
            itemBinding.textBannerSubtitle.setText(banner.subtitle);
            itemBinding.getRoot().setOnClickListener(v -> openProducts(null));
            binding.containerBanners.addView(itemBinding.getRoot());
        }
    }

    private void loadCategories() {
        categoryRepository.getAllCategories(new ResultCallback<List<CatalogModels.CategoryDto>>() {
            @Override
            public void onSuccess(List<CatalogModels.CategoryDto> data) {
                renderCategoryChips(data);
            }

            @Override
            public void onError(String message) {
                showHomeError(message);
            }
        });
    }

    private void renderCategoryChips(List<CatalogModels.CategoryDto> categories) {
        binding.containerCategories.removeAllViews();
        if (categories == null) {
            return;
        }

        for (CatalogModels.CategoryDto category : categories.subList(0, Math.min(categories.size(), 5))) {
            TextView chip = new TextView(requireContext());
            chip.setText(category.name);
            chip.setTextColor(ContextCompat.getColor(requireContext(), R.color.prm_primary));
            chip.setTextSize(13f);
            chip.setTypeface(chip.getTypeface(), android.graphics.Typeface.BOLD);
            chip.setPadding(dp(16), dp(10), dp(16), dp(10));
            chip.setBackgroundResource(R.drawable.bg_chip_unselected);
            LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.WRAP_CONTENT,
                    ViewGroup.LayoutParams.WRAP_CONTENT
            );
            layoutParams.setMarginEnd(dp(10));
            chip.setLayoutParams(layoutParams);
            chip.setOnClickListener(v -> openProducts(category.id));
            binding.containerCategories.addView(chip);
        }
    }

    private void loadFeaturedProducts() {
        showHomeLoading(true);
        productRepository.getProducts(1, 4, null, null, null, null, true, new ResultCallback<ProductModels.ProductListResponse>() {
            @Override
            public void onSuccess(ProductModels.ProductListResponse data) {
                showHomeLoading(false);
                showHomeError(null);
                renderFeaturedProducts(data != null ? data.products : null);
            }

            @Override
            public void onError(String message) {
                showHomeLoading(false);
                showHomeError(message);
            }
        });
    }

    private void renderFeaturedProducts(List<ProductModels.ProductResp> products) {
        binding.containerFeaturedProducts.removeAllViews();
        if (products == null || products.isEmpty()) {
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

            ItemProductShowcaseCardBinding leftBinding = bindProductCard(inflater, row, products.get(index), true);
            row.addView(leftBinding.getRoot(), buildWeightedLayoutParams(true));

            if (index + 1 < products.size()) {
                ItemProductShowcaseCardBinding rightBinding = bindProductCard(inflater, row, products.get(index + 1), true);
                row.addView(rightBinding.getRoot(), buildWeightedLayoutParams(false));
            } else {
                View spacer = new View(requireContext());
                row.addView(spacer, buildWeightedLayoutParams(false));
            }
            binding.containerFeaturedProducts.addView(row);
        }
    }

    private ItemProductShowcaseCardBinding bindProductCard(LayoutInflater inflater, ViewGroup parent,
                                                           ProductModels.ProductResp product, boolean hideActionButton) {
        ItemProductShowcaseCardBinding itemBinding = ItemProductShowcaseCardBinding.inflate(inflater, parent, false);
        itemBinding.textName.setText(product.productName);
        itemBinding.textMeta.setText(product.brandName + " | " + product.categoryName);
        itemBinding.textPriceCurrent.setText(currencyFormat.format(product.basePrice));
        itemBinding.textPriceOld.setText(currencyFormat.format(product.basePrice * 1.25));
        itemBinding.textPriceOld.setPaintFlags(itemBinding.textPriceOld.getPaintFlags() | android.graphics.Paint.STRIKE_THRU_TEXT_FLAG);
        itemBinding.buttonQuickAction.setVisibility(hideActionButton ? View.GONE : View.VISIBLE);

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
        itemBinding.buttonQuickAction.setOnClickListener(v -> addFirstVariantToCart(product));
        return itemBinding;
    }

    private void addFirstVariantToCart(ProductModels.ProductResp product) {
        ProductModels.ProductVariantResp variant = findFirstActiveVariant(product);
        if (variant == null) {
            openProductDetail(product.id);
            return;
        }
        cartRepository.addToCart(variant.id, 1, new ResultCallback<String>() {
            @Override
            public void onSuccess(String data) {
                showHomeError(null);
            }

            @Override
            public void onError(String message) {
                showHomeError(message);
            }
        });
    }

    private ProductModels.ProductVariantResp findFirstActiveVariant(ProductModels.ProductResp product) {
        if (product == null || product.variants == null) {
            return null;
        }
        for (ProductModels.ProductVariantResp variant : product.variants) {
            if (variant != null && variant.isActive) {
                return variant;
            }
        }
        return null;
    }

    private String firstImageUrl(ProductModels.ProductResp product) {
        if (product == null || product.images == null || product.images.isEmpty() || product.images.get(0) == null) {
            return null;
        }
        return product.images.get(0).imageUrl;
    }

    private LinearLayout.LayoutParams buildWeightedLayoutParams(boolean addEndMargin) {
        LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WRAP_CONTENT, 1f);
        if (addEndMargin) {
            layoutParams.setMarginEnd(dp(12));
        }
        return layoutParams;
    }

    private void initMap() {
        Configuration.getInstance().load(requireContext(), requireContext().getSharedPreferences("osmdroid", 0));
        mapView = new MapView(requireContext());
        mapView.setTileSource(TileSourceFactory.MAPNIK);
        mapView.setMultiTouchControls(true);
        binding.mapContainer.addView(mapView, new ViewGroup.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT,
                ViewGroup.LayoutParams.MATCH_PARENT
        ));

        GeoPoint shopPoint = new GeoPoint(10.7769, 106.6869);
        mapView.getController().setZoom(15.5);
        mapView.getController().setCenter(shopPoint);

        Marker marker = new Marker(mapView);
        marker.setPosition(shopPoint);
        marker.setAnchor(Marker.ANCHOR_CENTER, Marker.ANCHOR_BOTTOM);
        marker.setTitle("Badmini Shop");
        mapView.getOverlays().add(marker);
    }

    private void openProductDetail(String productId) {
        Bundle bundle = new Bundle();
        bundle.putString("productId", productId);
        Navigation.findNavController(requireView()).navigate(R.id.productDetailFragment, bundle);
    }

    private void openProducts(@Nullable String categoryId) {
        Bundle bundle = null;
        if (categoryId != null && !categoryId.trim().isEmpty()) {
            bundle = new Bundle();
            bundle.putString("selectedCategoryId", categoryId);
        }
        Navigation.findNavController(requireView()).navigate(R.id.productsFragment, bundle);
    }

    private void showHomeLoading(boolean isLoading) {
        binding.progressHome.setVisibility(isLoading ? View.VISIBLE : View.GONE);
    }

    private void showHomeError(@Nullable String message) {
        boolean visible = message != null && !message.trim().isEmpty();
        binding.textHomeError.setVisibility(visible ? View.VISIBLE : View.GONE);
        binding.textHomeError.setText(visible ? message : "");
    }

    private int dp(int value) {
        float density = getResources().getDisplayMetrics().density;
        return Math.round(value * density);
    }

    @Override
    public void onResume() {
        super.onResume();
        if (mapView != null) {
            mapView.onResume();
        }
    }

    @Override
    public void onPause() {
        super.onPause();
        if (mapView != null) {
            mapView.onPause();
        }
    }

    @Override
    public void onDestroyView() {
        if (mapView != null) {
            mapView.onDetach();
            mapView = null;
        }
        super.onDestroyView();
        binding = null;
    }

    private static class PromoBanner {
        private final String title;
        private final String subtitle;
        private final String label;
        private final int backgroundResId;

        private PromoBanner(String title, String subtitle, String label, int backgroundResId) {
            this.title = title;
            this.subtitle = subtitle;
            this.label = label;
            this.backgroundResId = backgroundResId;
        }
    }
}
