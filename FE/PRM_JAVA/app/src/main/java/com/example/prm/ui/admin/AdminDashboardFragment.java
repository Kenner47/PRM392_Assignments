package com.example.prm.ui.admin;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.navigation.NavOptions;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.session.SessionManager;
import com.example.prm.databinding.FragmentAdminDashboardBinding;

public class AdminDashboardFragment extends Fragment {

    private FragmentAdminDashboardBinding binding;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentAdminDashboardBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonLogout.setOnClickListener(v -> {
            new SessionManager(requireContext()).logout();
            NavOptions navOptions = new NavOptions.Builder()
                    .setPopUpTo(R.id.nav_graph, true)
                    .build();
            Navigation.findNavController(v).navigate(R.id.loginFragment, null, navOptions);
        });
        binding.buttonManageProducts.setOnClickListener(v -> Navigation.findNavController(v).navigate(R.id.adminProductsFragment));
        binding.buttonManageVouchers.setOnClickListener(v -> Navigation.findNavController(v).navigate(R.id.adminVouchersFragment));
        binding.buttonManageCategories.setOnClickListener(v -> Navigation.findNavController(v).navigate(R.id.adminCategoriesFragment));
        binding.buttonManageBrands.setOnClickListener(v -> Navigation.findNavController(v).navigate(R.id.adminBrandsFragment));
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        binding = null;
    }
}
