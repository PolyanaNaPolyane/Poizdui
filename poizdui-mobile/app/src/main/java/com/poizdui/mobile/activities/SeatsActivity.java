package com.poizdui.mobile.activities;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.poizdui.mobile.R;
import com.poizdui.mobile.api.ApiService;
import com.poizdui.mobile.api.RetrofitClient;
import com.poizdui.mobile.models.Wagon;

import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;
import com.poizdui.mobile.models.Seat;
import android.widget.LinearLayout;


public class SeatsActivity extends AppCompatActivity {

    private int selectedSeatNumber = -1;
    private int selectedWagonNumber = -1;
    private String selectedTrainCarId = null;

    private Button previousSelectedButton = null;



    @Override
    protected void onCreate(Bundle savedInstanceState) {

        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_seats);

        String trainId = getIntent().getStringExtra("trainId");
        String trainName = getIntent().getStringExtra("trainName");
        String trainType = getIntent().getStringExtra("trainType");

        String fromExtra = getIntent().getStringExtra("from");
        String toExtra = getIntent().getStringExtra("to");
        String dateExtra = getIntent().getStringExtra("date");

        String departure = getIntent().getStringExtra("departure");
        String arrival = getIntent().getStringExtra("arrival");
        String duration = getIntent().getStringExtra("duration");

        int availableSeats = getIntent().getIntExtra("availableSeats", 0);
        double price = getIntent().getDoubleExtra("price", 0);

        final String fromStation =
                (fromExtra == null || fromExtra.isEmpty())
                        ? "Київ-Пасажирський"
                        : fromExtra;

        final String toStation =
                (toExtra == null || toExtra.isEmpty())
                        ? "Харків-Пасажирський"
                        : toExtra;

        final String date =
                (dateExtra == null || dateExtra.isEmpty())
                        ? "2026-05-31"
                        : dateExtra;

        TextView textRoute = findViewById(R.id.textRoute);
        TextView textTrainName = findViewById(R.id.textTrainName);
        TextView textTripDate = findViewById(R.id.textTripDate);
        TextView textTripTime = findViewById(R.id.textTripTime);
        TextView textTrainNumber = findViewById(R.id.textTrainNumber);
        TextView textSelectedTripDate = findViewById(R.id.textSelectedTripDate);
        TextView textPrice = findViewById(R.id.textPrice);

        textRoute.setText(fromStation + " → " + toStation);
        textTrainName.setText(trainName + " · " + trainType);
        textTripDate.setText(date);
        textTripTime.setText(departure + " — " + arrival);
        textTrainNumber.setText(trainName);
        textSelectedTripDate.setText(date);
        textPrice.setText((int) price + "₴");

        loadWagonsFromApi(trainId, date);



        Button buttonGoPassenger = findViewById(R.id.buttonGoPassenger);

        buttonGoPassenger.setOnClickListener(v -> {
            if (selectedSeatNumber == -1) {
                Toast.makeText(
                        this,
                        "Спочатку оберіть місце",
                        Toast.LENGTH_SHORT
                ).show();
                return;
            }

            if (selectedTrainCarId == null) {
                Toast.makeText(
                        this,
                        "Спочатку оберіть вагон",
                        Toast.LENGTH_SHORT
                ).show();
                return;
            }

            Intent intent = new Intent(SeatsActivity.this, PassengerActivity.class);

            intent.putExtra("trainId", trainId);
            intent.putExtra("trainName", trainName);
            intent.putExtra("trainType", trainType);
            intent.putExtra("departure", departure);
            intent.putExtra("arrival", arrival);
            intent.putExtra("duration", duration);
            intent.putExtra("availableSeats", availableSeats);
            intent.putExtra("price", price);
            intent.putExtra("seatNumber", selectedSeatNumber);
            intent.putExtra("wagonNumber", selectedWagonNumber);
            intent.putExtra("trainCarId", selectedTrainCarId);
            intent.putExtra("from", fromStation);
            intent.putExtra("to", toStation);
            intent.putExtra("date", date);

            startActivity(intent);
        });


    }

    private void loadWagonsFromApi(String trainId, String date) {

        if (trainId == null || trainId.isEmpty()) {
            Toast.makeText(this, "Не передано trainId", Toast.LENGTH_SHORT).show();
            return;
        }

        ApiService apiService =
                RetrofitClient.getClient().create(ApiService.class);

        apiService.getWagons(trainId, date)
                .enqueue(new Callback<List<Wagon>>() {

                    @Override
                    public void onResponse(
                            Call<List<Wagon>> call,
                            Response<List<Wagon>> response
                    ) {
                        if (response.isSuccessful() && response.body() != null) {

                            List<Wagon> wagons = response.body();

                            if (wagons.isEmpty()) {
                                Toast.makeText(
                                        SeatsActivity.this,
                                        "Вагони не знайдено",
                                        Toast.LENGTH_SHORT
                                ).show();
                                return;
                            }

                            createWagonButtons(wagons);

                            // автоматично вибираємо перший вагон
                            selectWagon(wagons.get(0));

                        } else {
                            Toast.makeText(
                                    SeatsActivity.this,
                                    "Помилка отримання вагонів",
                                    Toast.LENGTH_SHORT
                            ).show();
                        }
                    }

                    @Override
                    public void onFailure(
                            Call<List<Wagon>> call,
                            Throwable t
                    ) {
                        Toast.makeText(
                                SeatsActivity.this,
                                "Wagons API error: " + t.getMessage(),
                                Toast.LENGTH_LONG
                        ).show();
                    }
                });


    }

    private void createWagonButtons(List<Wagon> wagons) {
        LinearLayout layoutWagonButtons = findViewById(R.id.layoutWagonButtons);
        layoutWagonButtons.removeAllViews();

        for (Wagon wagon : wagons) {
            Button button = new Button(this);

            button.setText("Вагон " + wagon.number);
            button.setAllCaps(false);
            button.setTextColor(getResources().getColor(R.color.dark_gray));
            button.setBackgroundResource(R.drawable.button_gray_rounded_login);

            LinearLayout.LayoutParams params = new LinearLayout.LayoutParams(
                    LinearLayout.LayoutParams.WRAP_CONTENT,
                    LinearLayout.LayoutParams.WRAP_CONTENT
            );

            params.setMargins(0, 0, 10, 0);
            button.setLayoutParams(params);
            button.setPadding(24, 8, 24, 8);

            button.setOnClickListener(v -> selectWagon(wagon));

            layoutWagonButtons.addView(button);
        }
    }


    private void selectWagon(Wagon wagon) {
        selectedTrainCarId = wagon.id;
        selectedWagonNumber = wagon.number;
        selectedSeatNumber = -1;
        previousSelectedButton = null;

        TextView textWagonNumber = findViewById(R.id.textWagonNumber);
        textWagonNumber.setText("Вагон " + selectedWagonNumber);

        TextView textSelectedSeat = findViewById(R.id.textSelectedSeat);
        textSelectedSeat.setText("Місце не обрано");

        renderSeats(wagon);
    }
    private void renderSeats(Wagon wagon) {
        TextView textSelectedSeat = findViewById(R.id.textSelectedSeat);

        for (int i = 1; i <= 56; i++) {
            int seatButtonId = getResources().getIdentifier(
                    "seat" + i,
                    "id",
                    getPackageName()
            );

            if (seatButtonId != 0) {
                Button seatButton = findViewById(seatButtonId);
                seatButton.setText(String.valueOf(i));
                seatButton.setEnabled(false);
                seatButton.setBackgroundResource(R.drawable.seat_busy);
                seatButton.setOnClickListener(null);
            }
        }

        for (Seat seat : wagon.seats) {
            int seatButtonId = getResources().getIdentifier(
                    "seat" + seat.number,
                    "id",
                    getPackageName()
            );

            if (seatButtonId != 0) {
                Button seatButton = findViewById(seatButtonId);

                seatButton.setText(String.valueOf(seat.number));
                seatButton.setBackgroundTintList(null);

                if (seat.isOccupied) {
                    seatButton.setBackgroundResource(R.drawable.seat_busy);
                    seatButton.setEnabled(false);
                    seatButton.setOnClickListener(null);
                } else {
                    seatButton.setBackgroundResource(R.drawable.seat_free);
                    seatButton.setEnabled(true);
                    seatButton.setTextColor(getResources().getColor(R.color.white));

                    seatButton.setOnClickListener(v -> {
                        Button clickedButton = (Button) v;

                        if (previousSelectedButton != null) {
                            previousSelectedButton.setBackgroundResource(R.drawable.seat_free);
                            previousSelectedButton.setBackgroundTintList(null);
                            previousSelectedButton.setTextColor(
                                    getResources().getColor(R.color.white)
                            );
                        }

                        selectedSeatNumber = seat.number;

                        clickedButton.setBackgroundResource(R.drawable.seat_selected);
                        clickedButton.setBackgroundTintList(null);
                        clickedButton.setTextColor(getResources().getColor(R.color.black));

                        previousSelectedButton = clickedButton;

                        textSelectedSeat.setText("Місце " + selectedSeatNumber);
                    });
                }
            }
        }
    }
    }