package com.example.prm.ui.profile;

import android.graphics.BitmapFactory;
import android.net.Uri;
import android.os.Bundle;
import android.util.Base64;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;

import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.contract.ActivityResultContracts;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.appcompat.app.AlertDialog;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;
import androidx.navigation.NavOptions;
import androidx.navigation.Navigation;

import com.example.prm.R;
import com.example.prm.data.remote.dto.AddressModels;
import com.example.prm.data.remote.dto.OrderModels;
import com.example.prm.data.remote.dto.ProfileModels;
import com.example.prm.data.repository.AccountRepository;
import com.example.prm.data.repository.AddressRepository;
import com.example.prm.data.repository.OrderRepository;
import com.example.prm.data.session.SessionManager;
import com.example.prm.databinding.DialogAddressFormBinding;
import com.example.prm.databinding.DialogProfileEditorBinding;
import com.example.prm.databinding.FragmentProfileBinding;
import com.example.prm.databinding.ItemProfileAddressCardBinding;
import com.example.prm.databinding.ItemProfileOrderCardBinding;
import com.example.prm.utils.ResultCallback;
import com.google.android.material.dialog.MaterialAlertDialogBuilder;
import com.squareup.picasso.Picasso;

import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.text.NumberFormat;
import java.util.List;
import java.util.Locale;

public class ProfileFragment extends Fragment {

    private FragmentProfileBinding binding;
    private final AccountRepository accountRepository = new AccountRepository();
    private final AddressRepository addressRepository = new AddressRepository();
    private final OrderRepository orderRepository = new OrderRepository();
    private final NumberFormat currencyFormat = NumberFormat.getCurrencyInstance(new Locale("vi", "VN"));

    private ProfileModels.ProfileResponse currentProfile;
    private boolean addressesExpanded;
    private boolean ordersExpanded;
    private String selectedAvatarBase64 = "";
    private Uri selectedAvatarUri;
    private DialogProfileEditorBinding profileDialogBinding;
    private ActivityResultLauncher<String> avatarPicker;

    @Override
    public void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        avatarPicker = registerForActivityResult(new ActivityResultContracts.GetContent(), uri -> {
            if (uri == null) {
                return;
            }
            selectedAvatarUri = uri;
            selectedAvatarBase64 = readUriAsBase64(uri);
            if (profileDialogBinding != null) {
                renderDialogAvatar(profileDialogBinding.imageAvatarPreview);
            }
        });
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentProfileBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        binding.buttonBack.setOnClickListener(v -> Navigation.findNavController(v).navigateUp());
        binding.buttonEditProfile.setOnClickListener(v -> showProfileDialog());
        binding.buttonAddAddress.setOnClickListener(v -> showAddressDialog(null));
        binding.buttonOpenMap.setOnClickListener(v -> openMapForAddress(null));
        binding.buttonToggleAddresses.setOnClickListener(v -> toggleAddressesSection());
        binding.buttonToggleOrders.setOnClickListener(v -> toggleOrdersSection());
        binding.buttonLogout.setOnClickListener(v -> {
            new SessionManager(requireContext()).logout();
            NavOptions navOptions = new NavOptions.Builder()
                    .setPopUpTo(R.id.nav_graph, true)
                    .build();
            Navigation.findNavController(v).navigate(R.id.loginFragment, null, navOptions);
        });

        updateSectionButtons();
        loadAll();
    }

    private void loadAll() {
        loadProfile();
        loadAddresses();
        loadOrders();
    }

    private void loadProfile() {
        accountRepository.getProfile(new ResultCallback<ProfileModels.ProfileResponse>() {
            @Override
            public void onSuccess(ProfileModels.ProfileResponse data) {
                if (data == null) {
                    return;
                }
                currentProfile = data;
                bindProfile(data);
                showError(null);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void bindProfile(ProfileModels.ProfileResponse data) {
        binding.textProfileName.setText(safe(data.fullName, "Profile"));
        binding.textProfileEmail.setText(safe(data.email, "No email"));
        binding.textProfileRole.setText(safe(data.roleDisplay, "Customer"));
        binding.textProfileFullName.setText(safe(data.fullName, "Not added"));
        binding.textProfilePhone.setText(safe(data.phone, "Not added"));
        binding.textProfileAddress.setText(safe(data.address, "Not added"));
        renderAvatar(binding.imageAvatar, data.avatarUrl);
    }

    private void renderAvatar(ImageView imageView, @Nullable String avatarValue) {
        if (avatarValue == null || avatarValue.trim().isEmpty()) {
            showAvatarPlaceholder(imageView);
            return;
        }

        if (avatarValue.startsWith("http://") || avatarValue.startsWith("https://")) {
            imageView.setPadding(0, 0, 0, 0);
            imageView.setColorFilter(null);
            Picasso.get()
                    .load(avatarValue)
                    .placeholder(R.drawable.bg_avatar_placeholder)
                    .error(android.R.drawable.ic_menu_myplaces)
                    .into(imageView);
            return;
        }

        try {
            byte[] imageBytes = Base64.decode(avatarValue, Base64.DEFAULT);
            imageView.setPadding(0, 0, 0, 0);
            imageView.setColorFilter(null);
            imageView.setImageBitmap(BitmapFactory.decodeByteArray(imageBytes, 0, imageBytes.length));
        } catch (Exception exception) {
            showAvatarPlaceholder(imageView);
        }
    }

    private void renderDialogAvatar(ImageView imageView) {
        if (selectedAvatarUri != null) {
            imageView.setPadding(0, 0, 0, 0);
            imageView.setColorFilter(null);
            imageView.setImageURI(selectedAvatarUri);
            return;
        }
        renderAvatar(imageView, currentProfile != null ? currentProfile.avatarUrl : null);
    }

    private void showAvatarPlaceholder(ImageView imageView) {
        imageView.setImageResource(android.R.drawable.ic_menu_myplaces);
        imageView.setPadding(dp(16), dp(16), dp(16), dp(16));
        imageView.setColorFilter(ContextCompat.getColor(requireContext(), R.color.prm_primary));
    }

    private void showProfileDialog() {
        if (currentProfile == null) {
            return;
        }

        selectedAvatarBase64 = "";
        selectedAvatarUri = null;
        profileDialogBinding = DialogProfileEditorBinding.inflate(getLayoutInflater());
        profileDialogBinding.editFullName.setText(currentProfile.fullName);
        profileDialogBinding.editPhone.setText(currentProfile.phone);
        profileDialogBinding.editAddress.setText(currentProfile.address);
        renderDialogAvatar(profileDialogBinding.imageAvatarPreview);
        profileDialogBinding.buttonChooseAvatar.setOnClickListener(v -> avatarPicker.launch("image/*"));

        AlertDialog dialog = new MaterialAlertDialogBuilder(requireContext())
                .setTitle("Update Profile")
                .setView(profileDialogBinding.getRoot())
                .setNegativeButton("Cancel", (dialogInterface, which) -> dialogInterface.dismiss())
                .setPositiveButton("Save", null)
                .create();

        dialog.setOnDismissListener(dialogInterface -> profileDialogBinding = null);
        dialog.setOnShowListener(dialogInterface -> dialog.getButton(AlertDialog.BUTTON_POSITIVE)
                .setOnClickListener(v -> updateProfile(dialog)));
        dialog.show();
    }

    private void updateProfile(AlertDialog dialog) {
        if (profileDialogBinding == null || currentProfile == null) {
            dialog.dismiss();
            return;
        }

        ProfileModels.UpdateProfileRequest request = new ProfileModels.UpdateProfileRequest(
                textOf(profileDialogBinding.editFullName),
                textOf(profileDialogBinding.editPhone),
                textOf(profileDialogBinding.editAddress),
                selectedAvatarBase64.isEmpty() ? safe(currentProfile.avatarUrl, "") : selectedAvatarBase64
        );

        accountRepository.updateProfile(request, new ResultCallback<ProfileModels.ProfileResponse>() {
            @Override
            public void onSuccess(ProfileModels.ProfileResponse data) {
                currentProfile = data != null ? data : currentProfile;
                bindProfile(currentProfile);
                showError(null);
                dialog.dismiss();
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void toggleAddressesSection() {
        addressesExpanded = !addressesExpanded;
        binding.sectionAddresses.setVisibility(addressesExpanded ? View.VISIBLE : View.GONE);
        updateSectionButtons();
        if (addressesExpanded) {
            loadAddresses();
        }
    }

    private void toggleOrdersSection() {
        ordersExpanded = !ordersExpanded;
        binding.sectionOrders.setVisibility(ordersExpanded ? View.VISIBLE : View.GONE);
        updateSectionButtons();
        if (ordersExpanded) {
            loadOrders();
        }
    }

    private void updateSectionButtons() {
        binding.buttonToggleAddresses.setText(addressesExpanded ? "Hide Addresses" : "View Addresses");
        binding.buttonToggleOrders.setText(ordersExpanded ? "Hide Orders" : "View Orders");
    }

    private void showAddressDialog(@Nullable AddressModels.AddressResponse address) {
        DialogAddressFormBinding dialogBinding = DialogAddressFormBinding.inflate(getLayoutInflater());
        boolean isEdit = address != null;

        if (isEdit) {
            dialogBinding.editRecipientName.setText(address.recipientName);
            dialogBinding.editPhone.setText(address.phone);
            dialogBinding.editProvince.setText(address.province);
            dialogBinding.editDistrict.setText(address.district);
            dialogBinding.editWard.setText(address.ward);
            dialogBinding.editDetailAddress.setText(address.detailAddress);
            dialogBinding.checkboxDefault.setChecked(address.isDefault);
        }

        AlertDialog dialog = new MaterialAlertDialogBuilder(requireContext())
                .setTitle(isEdit ? "Edit Address" : "Add Address")
                .setView(dialogBinding.getRoot())
                .setNegativeButton("Cancel", (dialogInterface, which) -> dialogInterface.dismiss())
                .setPositiveButton("Save", null)
                .create();

        dialog.setOnShowListener(dialogInterface -> dialog.getButton(AlertDialog.BUTTON_POSITIVE)
                .setOnClickListener(v -> saveAddress(dialogBinding, address, dialog)));
        dialog.show();
    }

    private void saveAddress(DialogAddressFormBinding dialogBinding,
                             @Nullable AddressModels.AddressResponse existingAddress,
                             AlertDialog dialog) {
        AddressModels.CreateAddressRequest request = new AddressModels.CreateAddressRequest(
                existingAddress != null ? existingAddress.id : null,
                textOf(dialogBinding.editRecipientName),
                textOf(dialogBinding.editPhone),
                textOf(dialogBinding.editProvince),
                textOf(dialogBinding.editDistrict),
                textOf(dialogBinding.editWard),
                textOf(dialogBinding.editDetailAddress),
                dialogBinding.checkboxDefault.isChecked()
        );

        ResultCallback<Void> callback = new ResultCallback<Void>() {
            @Override
            public void onSuccess(Void data) {
                showError(null);
                loadAddresses();
                if (!addressesExpanded) {
                    addressesExpanded = true;
                    binding.sectionAddresses.setVisibility(View.VISIBLE);
                    updateSectionButtons();
                }
                dialog.dismiss();
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        };

        if (existingAddress == null) {
            addressRepository.createAddress(request, callback);
        } else {
            addressRepository.updateAddress(request, callback);
        }
    }

    private void loadAddresses() {
        addressRepository.getAddresses(new ResultCallback<List<AddressModels.AddressResponse>>() {
            @Override
            public void onSuccess(List<AddressModels.AddressResponse> data) {
                renderAddresses(data);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void renderAddresses(List<AddressModels.AddressResponse> addresses) {
        binding.containerAddresses.removeAllViews();
        if (addresses == null || addresses.isEmpty()) {
            addEmptyState(binding.containerAddresses, "No saved addresses yet.");
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (AddressModels.AddressResponse address : addresses) {
            ItemProfileAddressCardBinding itemBinding = ItemProfileAddressCardBinding.inflate(inflater, binding.containerAddresses, false);
            itemBinding.textRecipient.setText(address.recipientName);
            itemBinding.textPhone.setText(safe(address.phone, ""));
            itemBinding.textFullAddress.setText(safe(address.fullAddress, ""));
            itemBinding.textDefaultBadge.setVisibility(address.isDefault ? View.VISIBLE : View.GONE);

            itemBinding.buttonSetDefault.setText(address.isDefault ? "Default" : "Set Default");
            itemBinding.buttonSetDefault.setEnabled(!address.isDefault);
            itemBinding.buttonSetDefault.setOnClickListener(v ->
                    addressRepository.setDefaultAddress(address.id, new ResultCallback<Void>() {
                        @Override
                        public void onSuccess(Void data) {
                            loadAddresses();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    })
            );

            itemBinding.buttonEdit.setOnClickListener(v -> showAddressDialog(address));
            itemBinding.buttonMap.setOnClickListener(v -> openMapForAddress(address.id));
            itemBinding.buttonDelete.setOnClickListener(v ->
                    addressRepository.deleteAddress(address.id, new ResultCallback<Void>() {
                        @Override
                        public void onSuccess(Void data) {
                            loadAddresses();
                        }

                        @Override
                        public void onError(String message) {
                            showError(message);
                        }
                    })
            );
            binding.containerAddresses.addView(itemBinding.getRoot());
        }
    }

    private void loadOrders() {
        orderRepository.getOrders(new ResultCallback<List<OrderModels.OrderResponse>>() {
            @Override
            public void onSuccess(List<OrderModels.OrderResponse> data) {
                renderOrders(data);
            }

            @Override
            public void onError(String message) {
                showError(message);
            }
        });
    }

    private void renderOrders(List<OrderModels.OrderResponse> orders) {
        binding.containerOrders.removeAllViews();
        if (orders == null || orders.isEmpty()) {
            addEmptyState(binding.containerOrders, "No orders yet.");
            return;
        }

        LayoutInflater inflater = LayoutInflater.from(requireContext());
        for (OrderModels.OrderResponse order : orders) {
            ItemProfileOrderCardBinding itemBinding = ItemProfileOrderCardBinding.inflate(inflater, binding.containerOrders, false);
            itemBinding.textOrderNumber.setText(safe(order.orderNumber, "Order"));
            itemBinding.textStatus.setText(safe(order.statusDisplay, "Unknown"));
            itemBinding.textTotal.setText("Total: " + currencyFormat.format(order.totalAmount));
            itemBinding.textShipping.setText(safe(order.shippingAddress, "No shipping address"));
            itemBinding.textDetails.setText(buildOrderDetails(order));
            binding.containerOrders.addView(itemBinding.getRoot());
        }
    }

    private String buildOrderDetails(OrderModels.OrderResponse order) {
        if (order == null || order.orderDetails == null || order.orderDetails.isEmpty()) {
            return "No order items";
        }
        StringBuilder builder = new StringBuilder();
        for (int index = 0; index < order.orderDetails.size(); index++) {
            OrderModels.OrderDetailResponse detail = order.orderDetails.get(index);
            if (index > 0) {
                builder.append("\n");
            }
            builder.append(detail.productName).append(" x").append(detail.quantity);
        }
        return builder.toString();
    }

    private void addEmptyState(ViewGroup container, String message) {
        TextView textView = new TextView(requireContext());
        textView.setText(message);
        textView.setTextColor(ContextCompat.getColor(requireContext(), R.color.prm_text_muted));
        textView.setTextSize(13f);
        container.addView(textView);
    }

    private void showError(String message) {
        boolean visible = message != null && !message.trim().isEmpty();
        binding.textError.setVisibility(visible ? View.VISIBLE : View.GONE);
        binding.textError.setText(visible ? message : "");
    }

    private void openMapForAddress(@Nullable String addressId) {
        Bundle bundle = new Bundle();
        if (addressId != null && !addressId.trim().isEmpty()) {
            bundle.putString("selectedAddressId", addressId);
        }
        Navigation.findNavController(requireView()).navigate(R.id.mapFragment, bundle);
    }

    private String readUriAsBase64(Uri uri) {
        try (InputStream inputStream = requireContext().getContentResolver().openInputStream(uri);
             ByteArrayOutputStream outputStream = new ByteArrayOutputStream()) {
            if (inputStream == null) {
                return "";
            }
            byte[] buffer = new byte[8192];
            int count;
            while ((count = inputStream.read(buffer)) != -1) {
                outputStream.write(buffer, 0, count);
            }
            return Base64.encodeToString(outputStream.toByteArray(), Base64.NO_WRAP);
        } catch (Exception exception) {
            showError("Unable to read selected image.");
            return "";
        }
    }

    private String textOf(com.google.android.material.textfield.TextInputEditText editText) {
        return editText.getText() != null ? editText.getText().toString().trim() : "";
    }

    private String safe(@Nullable String value, String fallback) {
        return value != null && !value.trim().isEmpty() ? value : fallback;
    }

    private int dp(int value) {
        float density = getResources().getDisplayMetrics().density;
        return Math.round(value * density);
    }

    @Override
    public void onDestroyView() {
        super.onDestroyView();
        binding = null;
        profileDialogBinding = null;
    }
}
