package com.poizdui.mobile.activities;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;

import androidx.appcompat.app.AppCompatActivity;

import com.poizdui.mobile.R;
import android.widget.PopupMenu;
import android.widget.TextView;
import android.widget.EditText;
import android.widget.Toast;
import android.widget.AutoCompleteTextView;
import android.widget.ArrayAdapter;

import android.text.Editable;
import android.text.TextWatcher;

import com.poizdui.mobile.api.ApiService;
import com.poizdui.mobile.api.RetrofitClient;
import com.poizdui.mobile.models.Station;

import java.util.ArrayList;
import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class MainActivity extends AppCompatActivity {

    private Button buttonHeaderLogin;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);

        buttonHeaderLogin = findViewById(R.id.buttonHeaderLogin);

        buttonHeaderLogin.setOnClickListener(v -> {
            Intent intent = new Intent(MainActivity.this, LoginActivity.class);
            startActivity(intent);
        });

        AutoCompleteTextView editFrom = findViewById(R.id.editFrom);
        AutoCompleteTextView editTo = findViewById(R.id.editTo);
        EditText editDate = findViewById(R.id.editDate);

        Button buttonSearch = findViewById(R.id.buttonSearch);

        setupStationAutocomplete(editFrom);
        setupStationAutocomplete(editTo);

        editFrom.setOnFocusChangeListener((v, hasFocus) -> {
            if (hasFocus) {
                editFrom.showDropDown();
            }
        });

        editTo.setOnFocusChangeListener((v, hasFocus) -> {
            if (hasFocus) {
                editTo.showDropDown();
            }
        });

        buttonSearch.setOnClickListener(v -> {
            String from = editFrom.getText().toString().trim();
            String to = editTo.getText().toString().trim();
            String date = editDate.getText().toString().trim();

            if (from.isEmpty() || to.isEmpty() || date.isEmpty()) {
                Toast.makeText(this, "Заповніть маршрут і дату", Toast.LENGTH_SHORT).show();
                return;
            }

            Intent intent = new Intent(MainActivity.this, TrainResultsActivity.class);

            intent.putExtra("from", from);
            intent.putExtra("to", to);
            intent.putExtra("date", date);

            startActivity(intent);
        });

        TextView buttonBurgerMenu = findViewById(R.id.buttonBurgerMenu);

        buttonBurgerMenu.setOnClickListener(v -> {
            PopupMenu popupMenu = new PopupMenu(MainActivity.this, buttonBurgerMenu);

            popupMenu.getMenu().add("Пошук квитків");
            popupMenu.getMenu().add("AI-помічник");
            popupMenu.getMenu().add("Сайт");
            popupMenu.getMenu().add("Мої квитки");
            popupMenu.getMenu().add("Профіль");

            popupMenu.setOnMenuItemClickListener(item -> {
                String title = item.getTitle().toString();

                if (title.equals("AI-помічник")) {
                    Intent intent = new Intent(MainActivity.this, AiAssistantActivity.class);
                    startActivity(intent);
                }

                if (title.equals("Мої квитки")) {
                    Intent intent = new Intent(MainActivity.this, MyTicketsActivity.class);
                    startActivity(intent);
                }

                if (title.equals("Профіль")) {
                    Intent intent = new Intent(MainActivity.this, ProfileActivity.class);
                    startActivity(intent);
                }
                return true;
            });

            popupMenu.show();
        });

    }

    private void setupStationAutocomplete(AutoCompleteTextView editText) {

        ArrayAdapter<String> adapter = new ArrayAdapter<>(
                this,
                android.R.layout.simple_dropdown_item_1line,
                new ArrayList<>()
        );

        editText.setAdapter(adapter);
        editText.setThreshold(1);

        editText.addTextChangedListener(new TextWatcher() {
            @Override
            public void beforeTextChanged(
                    CharSequence s,
                    int start,
                    int count,
                    int after
            ) {}

            @Override
            public void onTextChanged(
                    CharSequence s,
                    int start,
                    int before,
                    int count
            ) {
                String query = s.toString().trim();

                if (query.length() < 1) {
                    return;
                }

                ApiService apiService =
                        RetrofitClient.getClient().create(ApiService.class);

                apiService.searchStations(query).enqueue(new Callback<List<Station>>() {
                    @Override
                    public void onResponse(
                            Call<List<Station>> call,
                            Response<List<Station>> response
                    ) {
                        if (response.isSuccessful() && response.body() != null) {

                            adapter.clear();

                            for (Station station : response.body()) {
                                adapter.add(station.name);
                            }

                            adapter.notifyDataSetChanged();

                            if (!editText.isPopupShowing()) {
                                editText.showDropDown();
                            }
                        }
                    }

                    @Override
                    public void onFailure(
                            Call<List<Station>> call,
                            Throwable t
                    ) {
                        Toast.makeText(
                                MainActivity.this,
                                "Stations API error: " + t.getMessage(),
                                Toast.LENGTH_SHORT
                        ).show();
                    }
                });
            }

            @Override
            public void afterTextChanged(Editable s) {}
        });
    }
}