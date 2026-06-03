package com.poizdui.mobile.activities;

import android.content.Intent;
import android.os.Bundle;
import android.widget.PopupMenu;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import com.poizdui.mobile.R;
import com.poizdui.mobile.adapters.TrainAdapter;
import com.poizdui.mobile.api.ApiService;
import com.poizdui.mobile.api.RetrofitClient;
import com.poizdui.mobile.models.TrainSearchResult;

import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class TrainResultsActivity extends AppCompatActivity {

    private RecyclerView trainsRecyclerView;

    private String from;
    private String to;
    private String date;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_train_results);

        from = getIntent().getStringExtra("from");
        to = getIntent().getStringExtra("to");
        date = getIntent().getStringExtra("date");

        if (from == null || from.isEmpty()) {
            from = "Київ-Пасажирський";
        }

        if (to == null || to.isEmpty()) {
            to = "Харків-Пасажирський";
        }

        if (date == null || date.isEmpty()) {
            date = "2026-05-27";
        }

        trainsRecyclerView = findViewById(R.id.trainsRecyclerView);
        trainsRecyclerView.setLayoutManager(new LinearLayoutManager(this));

        TextView buttonBurgerMenu = findViewById(R.id.buttonBurgerMenu);

        buttonBurgerMenu.setOnClickListener(v -> {
            PopupMenu popupMenu =
                    new PopupMenu(TrainResultsActivity.this, buttonBurgerMenu);

            popupMenu.getMenu().add("На головну");
            popupMenu.getMenu().add("AI-помічник");
            popupMenu.getMenu().add("Сайт");

            popupMenu.setOnMenuItemClickListener(item -> {
                String title = item.getTitle().toString();

                if (title.equals("На головну")) {
                    Intent intent =
                            new Intent(
                                    TrainResultsActivity.this,
                                    MainActivity.class
                            );
                    startActivity(intent);
                }

                if (title.equals("AI-помічник")) {
                    Intent intent =
                            new Intent(
                                    TrainResultsActivity.this,
                                    AiAssistantActivity.class
                            );
                    startActivity(intent);
                }

                return true;
            });

            popupMenu.show();
        });

        loadTrains();
    }

    private void loadTrains() {
        ApiService apiService =
                RetrofitClient.getClient().create(ApiService.class);

        Call<List<TrainSearchResult>> call =
                apiService.searchTrains(from, to, date);

        call.enqueue(new Callback<List<TrainSearchResult>>() {
            @Override
            public void onResponse(
                    Call<List<TrainSearchResult>> call,
                    Response<List<TrainSearchResult>> response
            ) {
                if (response.isSuccessful() && response.body() != null) {
                    TrainAdapter adapter = new TrainAdapter(
                            response.body(),
                            from,
                            to,
                            date
                    );
                    trainsRecyclerView.setAdapter(adapter);

                    if (response.body().isEmpty()) {
                        Toast.makeText(
                                TrainResultsActivity.this,
                                "Рейсів не знайдено",
                                Toast.LENGTH_SHORT
                        ).show();
                    }
                } else {
                    Toast.makeText(
                            TrainResultsActivity.this,
                            "Помилка відповіді сервера",
                            Toast.LENGTH_SHORT
                    ).show();
                }
            }

            @Override
            public void onFailure(
                    Call<List<TrainSearchResult>> call,
                    Throwable t
            ) {
                Toast.makeText(
                        TrainResultsActivity.this,
                        "API error: " + t.getMessage(),
                        Toast.LENGTH_LONG
                ).show();
            }
        });
    }
}