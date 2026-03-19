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
import com.example.prm.databinding.FragmentLoginBinding;

public class LoginFragment extends Fragment {

    private FragmentLoginBinding binding;
    private LoginViewModel viewModel;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentLoginBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        viewModel = new ViewModelProvider(this).get(LoginViewModel.class);
        viewModel.setSessionManager(new SessionManager(requireContext()));

        binding.buttonSignIn.setOnClickListener(v -> viewModel.login(
                binding.editEmail.getText() != null ? binding.editEmail.getText().toString() : "",
                binding.editPassword.getText() != null ? binding.editPassword.getText().toString() : ""
        ));

        binding.textGoToRegister.setOnClickListener(v ->
                Navigation.findNavController(v).navigate(R.id.action_loginFragment_to_registerFragment)
        );

        observeUiState(view);
    }

    private void observeUiState(View view) {
        NavController navController = Navigation.findNavController(view);
        viewModel.getUiState().observe(getViewLifecycleOwner(), state -> {
            binding.progressBar.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
            binding.buttonSignIn.setEnabled(!state.isLoading());
            binding.textError.setText(state.getErrorMessage() != null ? state.getErrorMessage() : "");
            binding.textError.setVisibility(state.getErrorMessage() != null ? View.VISIBLE : View.GONE);

            if (state.isLoginSuccess()) {
                navController.navigate(R.id.action_loginFragment_to_homeFragment);
            }
        });
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        binding = null;
    }
}
