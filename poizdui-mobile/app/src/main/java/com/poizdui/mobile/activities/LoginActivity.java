package com.poizdui.mobile.activities;

import android.app.PendingIntent;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.widget.Button;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.poizdui.mobile.R;

import net.openid.appauth.AuthorizationException;
import net.openid.appauth.AuthorizationRequest;
import net.openid.appauth.AuthorizationResponse;
import net.openid.appauth.AuthorizationService;
import net.openid.appauth.AuthorizationServiceConfiguration;
import net.openid.appauth.ResponseTypeValues;

public class LoginActivity extends AppCompatActivity {

    private static final String IDENTITY_SERVER_URL = "http://10.0.2.2:5113";
    private static final String CLIENT_ID = "poizdui.mobile";
    private static final String REDIRECT_URI = "com.poizdui.mobile://callback";

    private AuthorizationService authService;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_login);

        authService = new AuthorizationService(this);

        Button buttonLogin = findViewById(R.id.buttonLogin);
        Button buttonRegister = findViewById(R.id.buttonRegister);
        Button buttonGoogle = findViewById(R.id.buttonGoogle);

        buttonLogin.setOnClickListener(v -> startOidcLogin(null));
        buttonGoogle.setOnClickListener(v -> startOidcLogin("Google"));

        buttonRegister.setOnClickListener(v -> {
            Uri registerUri = Uri.parse(IDENTITY_SERVER_URL + "/Account/Register");
            Intent browserIntent = new Intent(Intent.ACTION_VIEW, registerUri);
            startActivity(browserIntent);
        });

        handleAuthorizationResponse(getIntent());
    }

    @Override
    protected void onNewIntent(Intent intent) {
        super.onNewIntent(intent);
        handleAuthorizationResponse(intent);
    }

    private void startOidcLogin(String idpHint) {
        AuthorizationServiceConfiguration config =
                new AuthorizationServiceConfiguration(
                        Uri.parse(IDENTITY_SERVER_URL + "/connect/authorize"),
                        Uri.parse(IDENTITY_SERVER_URL + "/connect/token")
                );

        AuthorizationRequest.Builder requestBuilder =
                new AuthorizationRequest.Builder(
                        config,
                        CLIENT_ID,
                        ResponseTypeValues.CODE,
                        Uri.parse(REDIRECT_URI)
                )
                        .setScope("openid profile email poizdui.api offline_access");

        if (idpHint != null) {
            requestBuilder.setAdditionalParameters(
                    java.util.Collections.singletonMap(
                            "acr_values",
                            "idp:" + idpHint
                    )
            );
        }

        AuthorizationRequest request = requestBuilder.build();

        Intent completionIntent = new Intent(this, LoginActivity.class);
        completionIntent.addFlags(
                Intent.FLAG_ACTIVITY_SINGLE_TOP |
                        Intent.FLAG_ACTIVITY_CLEAR_TOP
        );

        Intent cancelIntent = new Intent(this, LoginActivity.class);
        cancelIntent.putExtra("cancelled", true);

        authService.performAuthorizationRequest(
                request,
                PendingIntent.getActivity(
                        this,
                        0,
                        completionIntent,
                        PendingIntent.FLAG_UPDATE_CURRENT |
                                PendingIntent.FLAG_MUTABLE
                ),
                PendingIntent.getActivity(
                        this,
                        1,
                        cancelIntent,
                        PendingIntent.FLAG_UPDATE_CURRENT |
                                PendingIntent.FLAG_MUTABLE
                )
        );
    }

    private void handleAuthorizationResponse(Intent intent) {
        if (intent == null || intent.getData() == null) {
            return;
        }

        AuthorizationResponse response =
                AuthorizationResponse.fromIntent(intent);

        AuthorizationException error =
                AuthorizationException.fromIntent(intent);

        if (error != null) {
            Toast.makeText(
                    this,
                    "Login failed: " + error.getMessage(),
                    Toast.LENGTH_LONG
            ).show();
            return;
        }

        if (response != null) {
            authService.performTokenRequest(
                    response.createTokenExchangeRequest(),
                    (tokenResponse, tokenException) -> {

                        if (tokenException != null) {
                            runOnUiThread(() ->
                                    Toast.makeText(
                                            this,
                                            "Token exchange failed: " +
                                                    tokenException.getMessage(),
                                            Toast.LENGTH_LONG
                                    ).show()
                            );
                            return;
                        }

                        if (tokenResponse != null) {
                            String accessToken = tokenResponse.accessToken;
                            String idToken = tokenResponse.idToken;
                            String refreshToken = tokenResponse.refreshToken;

                            getSharedPreferences("auth", MODE_PRIVATE)
                                    .edit()
                                    .putString("access_token", accessToken)
                                    .putString("id_token", idToken)
                                    .putString("refresh_token", refreshToken)
                                    .apply();

                            runOnUiThread(() -> {
                                Intent mainIntent = new Intent(
                                        this,
                                        MainActivity.class
                                );

                                mainIntent.addFlags(
                                        Intent.FLAG_ACTIVITY_CLEAR_TOP |
                                                Intent.FLAG_ACTIVITY_NEW_TASK
                                );

                                startActivity(mainIntent);
                                finish();
                            });
                        }
                    }
            );
        }
    }

    @Override
    protected void onDestroy() {
        super.onDestroy();

        if (authService != null) {
            authService.dispose();
        }
    }
}