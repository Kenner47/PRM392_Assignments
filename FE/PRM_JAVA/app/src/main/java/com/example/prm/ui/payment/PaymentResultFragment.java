package com.example.prm.ui.payment;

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
import com.example.prm.databinding.FragmentPaymentResultBinding;

public class PaymentResultFragment extends Fragment {

    private FragmentPaymentResultBinding binding;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentPaymentResultBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        Bundle args = getArguments();
        String orderId = args != null ? valueOrEmpty(args.getString("orderId")) : "";
        String resultCode = args != null ? valueOrEmpty(args.getString("resultCode")) : "-1";
        boolean success = "0".equals(resultCode);

        binding.textResultTitle.setText(success ? "Thanh toan thanh cong" : "Thanh toan that bai");
        binding.textOrderId.setText("OrderId: " + (orderId.isEmpty() ? "N/A" : orderId));
        binding.textResultCode.setText("ResultCode: " + resultCode);
        binding.textResultMessage.setText(success
                ? "Thanh toan cua ban da duoc ghi nhan. Ban co the quay ve trang chu de tiep tuc mua sam."
                : "He thong nhan duoc ket qua thanh toan that bai. Ban co the quay ve trang chu va thu lai sau.");

        binding.buttonGoHome.setOnClickListener(v -> navigateToHome());
    }

    private void navigateToHome() {
        NavOptions navOptions = new NavOptions.Builder()
                .setPopUpTo(R.id.nav_graph, true)
                .build();
        Navigation.findNavController(requireView()).navigate(R.id.homeFragment, null, navOptions);
    }

    private String valueOrEmpty(String value) {
        return value != null ? value : "";
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        binding = null;
    }
}
