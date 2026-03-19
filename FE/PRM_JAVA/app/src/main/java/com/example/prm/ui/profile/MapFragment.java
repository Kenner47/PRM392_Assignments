package com.example.prm.ui.profile;

import android.Manifest;
import android.content.pm.PackageManager;
import android.location.Address;
import android.location.Geocoder;
import android.location.Location;
import android.location.LocationManager;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;

import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.contract.ActivityResultContracts;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;

import com.example.prm.data.remote.dto.AddressModels;
import com.example.prm.data.repository.AddressRepository;
import com.example.prm.databinding.FragmentMapBinding;
import com.example.prm.utils.ResultCallback;

import org.osmdroid.config.Configuration;
import org.osmdroid.tileprovider.tilesource.TileSourceFactory;
import org.osmdroid.util.GeoPoint;
import org.osmdroid.views.MapView;
import org.osmdroid.views.overlay.Marker;

import java.util.ArrayList;
import java.util.List;
import java.util.Locale;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

public class MapFragment extends Fragment {

    private static final double DEFAULT_LAT = 10.7769;
    private static final double DEFAULT_LNG = 106.6869;

    private FragmentMapBinding binding;
    private MapView mapView;
    private Marker mapMarker;

    private final AddressRepository addressRepository = new AddressRepository();
    private final List<AddressModels.AddressResponse> addresses = new ArrayList<>();
    private final ExecutorService geocodeExecutor = Executors.newSingleThreadExecutor();

    private ActivityResultLauncher<String[]> locationPermissionLauncher;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container, @Nullable Bundle savedInstanceState) {
        binding = FragmentMapBinding.inflate(inflater, container, false);
        return binding.getRoot();
    }

    @Override
    public void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        locationPermissionLauncher = registerForActivityResult(
                new ActivityResultContracts.RequestMultiplePermissions(),
                result -> focusOnCurrentLocation()
        );
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        Configuration.getInstance().load(requireContext(), requireContext().getSharedPreferences("osmdroid", 0));

        mapView = new MapView(requireContext());
        mapView.setTileSource(TileSourceFactory.MAPNIK);
        mapView.setMultiTouchControls(true);
        binding.mapContainer.addView(mapView, new ViewGroup.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT,
                ViewGroup.LayoutParams.MATCH_PARENT
        ));
        centerMap(DEFAULT_LAT, DEFAULT_LNG, "PRM Shop", "Default map position");

        binding.spinnerAddresses.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view1, int position, long id) {
                renderAddressInfo(getSelectedAddress());
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {
            }
        });

        binding.buttonFocusAddress.setOnClickListener(v -> focusSelectedAddress());
        binding.buttonMyLocation.setOnClickListener(v -> requestLocationOrFocus());

        loadAddresses();
    }

    private void loadAddresses() {
        addressRepository.getAddresses(new ResultCallback<List<AddressModels.AddressResponse>>() {
            @Override
            public void onSuccess(List<AddressModels.AddressResponse> data) {
                addresses.clear();
                if (data != null) {
                    addresses.addAll(data);
                }
                bindAddressPicker();
            }

            @Override
            public void onError(String message) {
                binding.textMapStatus.setText(message);
            }
        });
    }

    private void bindAddressPicker() {
        List<String> labels = new ArrayList<>();
        for (AddressModels.AddressResponse address : addresses) {
            StringBuilder label = new StringBuilder(address.recipientName);
            if (address.isDefault) {
                label.append(" (Default)");
            }
            labels.add(label.toString());
        }

        if (labels.isEmpty()) {
            labels.add("No address available");
        }

        ArrayAdapter<String> adapter = new ArrayAdapter<>(requireContext(), android.R.layout.simple_spinner_item, labels);
        adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        binding.spinnerAddresses.setAdapter(adapter);

        int selectedIndex = findInitialAddressIndex();
        binding.spinnerAddresses.setSelection(selectedIndex);
        renderAddressInfo(getSelectedAddress());

        if (!addresses.isEmpty()) {
            focusSelectedAddress();
        } else {
            binding.textMapStatus.setText("Create an address in profile first, then return here to preview it on the map.");
        }
    }

    private int findInitialAddressIndex() {
        String selectedAddressId = getArguments() != null ? getArguments().getString("selectedAddressId") : null;
        if (selectedAddressId != null) {
            for (int i = 0; i < addresses.size(); i++) {
                if (selectedAddressId.equals(addresses.get(i).id)) {
                    return i;
                }
            }
        }

        for (int i = 0; i < addresses.size(); i++) {
            if (addresses.get(i).isDefault) {
                return i;
            }
        }
        return 0;
    }

    private void renderAddressInfo(@Nullable AddressModels.AddressResponse address) {
        if (address == null) {
            binding.textRecipient.setText("No address selected");
            binding.textPhone.setText("");
            binding.textFullAddress.setText("");
            return;
        }

        binding.textRecipient.setText(address.recipientName);
        binding.textPhone.setText(address.phone);
        binding.textFullAddress.setText(address.fullAddress);
    }

    private void focusSelectedAddress() {
        AddressModels.AddressResponse address = getSelectedAddress();
        if (address == null) {
            binding.textMapStatus.setText("No saved address to locate.");
            return;
        }

        binding.textMapStatus.setText("Locating " + address.recipientName + "...");
        geocodeAddress(address);
    }

    private void geocodeAddress(AddressModels.AddressResponse address) {
        geocodeExecutor.execute(() -> {
            try {
                Geocoder geocoder = new Geocoder(requireContext(), Locale.getDefault());
                List<Address> results = geocoder.getFromLocationName(address.fullAddress, 1);

                if (results != null && !results.isEmpty()) {
                    Address result = results.get(0);
                    requireActivity().runOnUiThread(() -> {
                        if (binding == null) {
                            return;
                        }
                        centerMap(
                                result.getLatitude(),
                                result.getLongitude(),
                                address.recipientName,
                                address.fullAddress
                        );
                        binding.textMapStatus.setText("Showing selected address on map.");
                    });
                } else {
                    requireActivity().runOnUiThread(() -> {
                        if (binding != null) {
                            binding.textMapStatus.setText("Could not resolve this address precisely. Showing default city center instead.");
                        }
                    });
                }
            } catch (Exception exception) {
                requireActivity().runOnUiThread(() -> {
                    if (binding != null) {
                        binding.textMapStatus.setText("Geocoding failed: " + exception.getMessage());
                    }
                });
            }
        });
    }

    private void requestLocationOrFocus() {
        if (ContextCompat.checkSelfPermission(requireContext(), Manifest.permission.ACCESS_FINE_LOCATION) == PackageManager.PERMISSION_GRANTED
                || ContextCompat.checkSelfPermission(requireContext(), Manifest.permission.ACCESS_COARSE_LOCATION) == PackageManager.PERMISSION_GRANTED) {
            focusOnCurrentLocation();
            return;
        }

        locationPermissionLauncher.launch(new String[]{
                Manifest.permission.ACCESS_FINE_LOCATION,
                Manifest.permission.ACCESS_COARSE_LOCATION
        });
    }

    private void focusOnCurrentLocation() {
        try {
            LocationManager locationManager = (LocationManager) requireContext().getSystemService(android.content.Context.LOCATION_SERVICE);
            if (locationManager == null) {
                binding.textMapStatus.setText("Location service is unavailable on this device.");
                return;
            }

            Location bestLocation = null;
            List<String> providers = locationManager.getProviders(true);
            for (String provider : providers) {
                if (ContextCompat.checkSelfPermission(requireContext(), Manifest.permission.ACCESS_FINE_LOCATION) != PackageManager.PERMISSION_GRANTED
                        && ContextCompat.checkSelfPermission(requireContext(), Manifest.permission.ACCESS_COARSE_LOCATION) != PackageManager.PERMISSION_GRANTED) {
                    binding.textMapStatus.setText("Location permission was denied.");
                    return;
                }

                Location location = locationManager.getLastKnownLocation(provider);
                if (location == null) {
                    continue;
                }
                if (bestLocation == null || location.getAccuracy() < bestLocation.getAccuracy()) {
                    bestLocation = location;
                }
            }

            if (bestLocation == null) {
                binding.textMapStatus.setText("Current location is not available yet. Try again after enabling GPS.");
                return;
            }

            centerMap(
                    bestLocation.getLatitude(),
                    bestLocation.getLongitude(),
                    "Your Location",
                    "Current device position"
            );
            binding.textMapStatus.setText("Showing your current location.");
        } catch (Exception exception) {
            binding.textMapStatus.setText("Cannot access location: " + exception.getMessage());
        }
    }

    private void centerMap(double latitude, double longitude, String title, String snippet) {
        if (mapView == null) {
            return;
        }

        GeoPoint point = new GeoPoint(latitude, longitude);
        mapView.getController().setZoom(16.0);
        mapView.getController().setCenter(point);

        if (mapMarker == null) {
            mapMarker = new Marker(mapView);
            mapMarker.setAnchor(Marker.ANCHOR_CENTER, Marker.ANCHOR_BOTTOM);
            mapView.getOverlays().add(mapMarker);
        }

        mapMarker.setPosition(point);
        mapMarker.setTitle(title);
        mapMarker.setSubDescription(snippet);
        mapMarker.showInfoWindow();
        mapView.invalidate();
    }

    @Nullable
    private AddressModels.AddressResponse getSelectedAddress() {
        if (addresses.isEmpty()) {
            return null;
        }

        int position = binding.spinnerAddresses.getSelectedItemPosition();
        if (position < 0 || position >= addresses.size()) {
            return addresses.get(0);
        }
        return addresses.get(position);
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

    @Override
    public void onDestroy() {
        super.onDestroy();
        geocodeExecutor.shutdownNow();
    }
}
