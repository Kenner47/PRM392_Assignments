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
import com.example.prm.data.repository.CategoryRepository;
import com.example.prm.databinding.FragmentAdminCategoriesBinding;
import com.example.prm.databinding.ItemActionCardBinding;
import com.example.prm.utils.ResultCallback;
import com.google.android.material.snackbar.Snackbar;

import java.util.List;

public class AdminCategoriesFragment extends Fragment {

    private FragmentAdminCategoriesBinding binding;
    private final CategoryRepository categoryRepository = new CategoryRepository();
    private String editingCategoryId;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentAdminCategoriesBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonSave.setOnClickListener(v -> saveCategory());
        binding.buttonClear.setOnClickListener(v -> resetForm());
        loadCategories();
    }

    private void loadCategories() {
        categoryRepository.getAllCategories(new ResultCallback<List<CatalogModels.CategoryDto>>() {
            @Override
            public void onSuccess(List<CatalogModels.CategoryDto> data) {
                renderCategories(data);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void renderCategories(List<CatalogModels.CategoryDto> categories) {
        binding.containerCategories.removeAllViews();
        if (categories == null) {
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (CatalogModels.CategoryDto category : categories) {
            ItemActionCardBinding itemBinding = ItemActionCardBinding.inflate(inflater, binding.containerCategories, false);
            itemBinding.textTitle.setText(category.name);
            itemBinding.textSubtitle.setText(category.description != null ? category.description : "");
            itemBinding.buttonPrimary.setText("Edit");
            itemBinding.buttonPrimary.setOnClickListener(v -> {
                editingCategoryId = category.id;
                binding.editName.setText(category.name);
                binding.editDescription.setText(category.description);
                binding.buttonSave.setText("Update");
                binding.editName.requestFocus();
            });
            itemBinding.buttonSecondary.setVisibility(View.VISIBLE);
            itemBinding.buttonSecondary.setText("Delete");
            itemBinding.buttonSecondary.setOnClickListener(v ->
                    categoryRepository.deleteCategory(category.id, new ResultCallback<Void>() {
                        @Override
                        public void onSuccess(Void data) {
                            showSuccessMessage("Category deleted successfully");
                            loadCategories();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    })
            );
            itemBinding.buttonTertiary.setVisibility(View.GONE);
            binding.containerCategories.addView(itemBinding.getRoot());
        }
    }

    private void saveCategory() {
        String name = textOf(binding.editName);
        String description = textOf(binding.editDescription);

        if (name.isEmpty()) {
            binding.editName.setError("Name is required");
            return;
        }

        boolean isUpdate = editingCategoryId != null;

        ResultCallback<CatalogModels.CategoryDto> callback = new ResultCallback<CatalogModels.CategoryDto>() {
            @Override
            public void onSuccess(CatalogModels.CategoryDto data) {
                showSuccessMessage(isUpdate ? "Category updated successfully" : "Category created successfully");
                resetForm();
                loadCategories();
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        };

        if (!isUpdate) {
            categoryRepository.createCategory(name, description, callback);
        } else {
            categoryRepository.updateCategory(editingCategoryId, name, description, callback);
        }
    }

    private void resetForm() {
        editingCategoryId = null;
        binding.editName.setText("");
        binding.editDescription.setText("");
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
