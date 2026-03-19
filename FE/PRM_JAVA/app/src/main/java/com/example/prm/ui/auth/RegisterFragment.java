package com.example.prm.ui.auth;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;
import androidx.navigation.NavController;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.session.SessionManager;
import com.example.prm.databinding.FragmentRegisterBinding;
import com.google.android.material.textfield.TextInputEditText;

public class RegisterFragment extends Fragment {

    private FragmentRegisterBinding binding;
    private RegisterViewModel viewModel;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentRegisterBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        viewModel = new ViewModelProvider(this).get(RegisterViewModel.class);
        viewModel.setSessionManager(new SessionManager(requireContext()));

        binding.buttonSignUp.setOnClickListener(v -> submitRegistration());

        binding.textGoToLogin.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());

        observeUiState(view);
    }

    private void submitRegistration() {
        String password = safeText(binding.editPassword);
        String confirmPassword = safeText(binding.editConfirmPassword);

        if (!password.equals(confirmPassword)) {
            binding.textError.setText("Passwords do not match.");
            binding.textError.setVisibility(View.VISIBLE);
            return;
        }

        binding.textError.setVisibility(View.GONE);
        viewModel.register(
                safeText(binding.editFullName),
                safeText(binding.editEmail),
                password,
                safeText(binding.editPhone)
        );
    }

    private void observeUiState(View view) {
        NavController navController = Navigation.findNavController(view);
        viewModel.getUiState().observe(getViewLifecycleOwner(), state -> {
            binding.progressBar.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
            binding.buttonSignUp.setEnabled(!state.isLoading());
            binding.textError.setText(state.getErrorMessage() != null ? state.getErrorMessage() : "");
            binding.textError.setVisibility(state.getErrorMessage() != null ? View.VISIBLE : View.GONE);

            if (state.isRegisterSuccess()) {
                navController.navigate(R.id.action_registerFragment_to_homeFragment);
            }
        });
    }

    private String safeText(TextInputEditText editText) {
        return editText.getText() != null ? editText.getText().toString() : "";
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        binding = null;
    }
}
