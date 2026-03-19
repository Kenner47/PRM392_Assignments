package com.example.prm.data.remote;

import android.util.Log;

import com.example.prm.data.session.SessionManager;

import java.security.SecureRandom;
import java.security.cert.X509Certificate;

import javax.net.ssl.HostnameVerifier;
import javax.net.ssl.SSLContext;
import javax.net.ssl.SSLSession;
import javax.net.ssl.TrustManager;
import javax.net.ssl.X509TrustManager;

import okhttp3.Interceptor;
import okhttp3.OkHttpClient;
import okhttp3.logging.HttpLoggingInterceptor;
import retrofit2.Retrofit;
import retrofit2.converter.gson.GsonConverterFactory;

public final class RetrofitClient {

    private static final String TAG = "RetrofitClient";
    private static final String BASE_URL = "https://10.0.2.2:5001/api/";

    private static SessionManager sessionManager;
    private static Retrofit retrofit;

    private RetrofitClient() {
    }

    public static void initSessionManager(SessionManager manager) {
        sessionManager = manager;
    }

    public static synchronized <T> T createService(Class<T> serviceClass) {
        if (retrofit == null) {
            retrofit = buildRetrofit();
        }
        return retrofit.create(serviceClass);
    }

    private static Retrofit buildRetrofit() {
        HttpLoggingInterceptor loggingInterceptor = new HttpLoggingInterceptor();
        loggingInterceptor.setLevel(HttpLoggingInterceptor.Level.BODY);

        Interceptor authInterceptor = chain -> {
            String token = sessionManager != null ? sessionManager.getAccessToken() : null;
            okhttp3.Request.Builder requestBuilder = chain.request().newBuilder();
            if (token != null && !token.trim().isEmpty()) {
                requestBuilder.addHeader("Authorization", "Bearer " + token);
            } else {
                Log.w(TAG, "No token available for authenticated request");
            }
            return chain.proceed(requestBuilder.build());
        };

        OkHttpClient client = buildUnsafeClient()
                .newBuilder()
                .addInterceptor(authInterceptor)
                .addInterceptor(loggingInterceptor)
                .build();

        return new Retrofit.Builder()
                .baseUrl(BASE_URL)
                .client(client)
                .addConverterFactory(GsonConverterFactory.create())
                .build();
    }

    private static OkHttpClient buildUnsafeClient() {
        try {
            TrustManager[] trustAllCerts = new TrustManager[]{
                    new X509TrustManager() {
                        @Override
                        public void checkClientTrusted(X509Certificate[] chain, String authType) {
                        }

                        @Override
                        public void checkServerTrusted(X509Certificate[] chain, String authType) {
                        }

                        @Override
                        public X509Certificate[] getAcceptedIssuers() {
                            return new X509Certificate[0];
                        }
                    }
            };

            SSLContext sslContext = SSLContext.getInstance("SSL");
            sslContext.init(null, trustAllCerts, new SecureRandom());

            HostnameVerifier allowAllHosts = new HostnameVerifier() {
                @Override
                public boolean verify(String hostname, SSLSession session) {
                    return true;
                }
            };

            return new OkHttpClient.Builder()
                    .sslSocketFactory(sslContext.getSocketFactory(), (X509TrustManager) trustAllCerts[0])
                    .hostnameVerifier(allowAllHosts)
                    .build();
        } catch (Exception exception) {
            throw new RuntimeException("Unable to create unsafe HTTP client", exception);
        }
    }
}
