package com.example.prm.ui.admin;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.remote.dto.CatalogModels;
import com.example.prm.data.repository.BrandRepository;
import com.example.prm.databinding.FragmentAdminBrandsBinding;
import com.example.prm.databinding.ItemActionCardBinding;
import com.example.prm.utils.ResultCallback;
import com.google.android.material.snackbar.Snackbar;

import java.util.List;

public class AdminBrandsFragment extends Fragment {

    private FragmentAdminBrandsBinding binding;
    private final BrandRepository brandRepository = new BrandRepository();
    private String editingBrandId;
    private boolean currentBrandActive = true;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentAdminBrandsBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonSave.setOnClickListener(v -> saveBrand());
        binding.buttonClear.setOnClickListener(v -> resetForm());
        loadBrands();
    }

    private void loadBrands() {
        brandRepository.getAllBrands(new ResultCallback<List<CatalogModels.BrandDto>>() {
            @Override
            public void onSuccess(List<CatalogModels.BrandDto> data) {
                renderBrands(data);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void renderBrands(List<CatalogModels.BrandDto> brands) {
        binding.containerBrands.removeAllViews();
        if (brands == null) {
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (CatalogModels.BrandDto brand : brands) {
            ItemActionCardBinding itemBinding = ItemActionCardBinding.inflate(inflater, binding.containerBrands, false);
            itemBinding.textTitle.setText(brand.name);
            itemBinding.textSubtitle.setText(brand.description != null ? brand.description : "");
            itemBinding.buttonPrimary.setText("Edit");
            itemBinding.buttonPrimary.setOnClickListener(v -> {
                editingBrandId = brand.id;
                binding.editName.setText(brand.name);
                binding.editDescription.setText(brand.description);
                binding.editCountry.setText(brand.country != null ? brand.country : "");
                binding.editLogoUrl.setText(brand.logoUrl != null ? brand.logoUrl : "");
                currentBrandActive = brand.isActive;
                binding.buttonSave.setText("Update");
                binding.editName.requestFocus();
            });
            itemBinding.buttonSecondary.setVisibility(View.VISIBLE);
            itemBinding.buttonSecondary.setText("Delete");
            itemBinding.buttonSecondary.setOnClickListener(v ->
                    brandRepository.deleteBrand(brand.id, new ResultCallback<Void>() {
                        @Override
                        public void onSuccess(Void data) {
                            showSuccessMessage("Brand deleted successfully");
                            loadBrands();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    })
            );
            itemBinding.buttonTertiary.setVisibility(View.GONE);
            binding.containerBrands.addView(itemBinding.getRoot());
        }
    }

    private void saveBrand() {
        String name = textOf(binding.editName);
        String description = textOf(binding.editDescription);
        String country = textOf(binding.editCountry);
        String logoUrl = textOf(binding.editLogoUrl);

        if (name.isEmpty()) {
            binding.editName.setError("Name is required");
            return;
        }

        boolean isUpdate = editingBrandId != null;

        ResultCallback<CatalogModels.BrandDto> callback = new ResultCallback<CatalogModels.BrandDto>() {
            @Override
            public void onSuccess(CatalogModels.BrandDto data) {
                showSuccessMessage(isUpdate ? "Brand updated successfully" : "Brand created successfully");
                resetForm();
                loadBrands();
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        };
        if (!isUpdate) {
            brandRepository.createBrand(name, description, logoUrl, country, true, callback);
        } else {
            brandRepository.updateBrand(editingBrandId, name, description, logoUrl, country, currentBrandActive, callback);
        }
    }

    private void resetForm() {
        editingBrandId = null;
        currentBrandActive = true;
        binding.editName.setText("");
        binding.editDescription.setText("");
        binding.editCountry.setText("");
        binding.editLogoUrl.setText("");
        binding.buttonSave.setText("Save");
        binding.editName.setError(null);
        showError(null);
    }

    private String textOf(com.google.android.material.textfield.TextInputEditText editText) {
        return editText.getText() != null ? editText.getText().toString().trim() : "";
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
