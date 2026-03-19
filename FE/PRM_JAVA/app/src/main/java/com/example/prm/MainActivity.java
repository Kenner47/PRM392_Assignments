package com.example.prm;

import android.os.Bundle;

import androidx.appcompat.app.AppCompatActivity;
import androidx.navigation.NavController;
import androidx.navigation.fragment.NavHostFragment;

import com.example.prm.data.remote.RetrofitClient;
import com.example.prm.data.session.SessionManager;
import com.example.prm.databinding.ActivityMainBinding;

public class MainActivity extends AppCompatActivity {

    private ActivityMainBinding binding;
    private NavController navController;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        binding = ActivityMainBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());

        SessionManager sessionManager = new SessionManager(this);
        RetrofitClient.initSessionManager(sessionManager);

        NavHostFragment navHostFragment =
                (NavHostFragment) getSupportFragmentManager().findFragmentById(R.id.nav_host_fragment);

        if (navHostFragment == null) {
            return;
        }

        navController = navHostFragment.getNavController();
        boolean hasDeepLink = getIntent() != null && getIntent().getData() != null;
        if (savedInstanceState == null && sessionManager.isLoggedIn() && !hasDeepLink) {
            binding.getRoot().post(() -> navController.navigate(R.id.homeFragment));
        }
    }

    @Override
    protected void onNewIntent(android.content.Intent intent) {
        super.onNewIntent(intent);
        setIntent(intent);
        if (navController != null && intent != null && intent.getData() != null) {
            navController.handleDeepLink(intent);
        }
    }
}
