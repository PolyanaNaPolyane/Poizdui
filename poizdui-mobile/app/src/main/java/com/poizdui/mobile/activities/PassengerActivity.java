package com.poizdui.mobile.activities;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.poizdui.mobile.R;
import com.poizdui.mobile.api.ApiService;
import com.poizdui.mobile.api.RetrofitClient;
import com.poizdui.mobile.models.ReserveTicketRequest;
import com.poizdui.mobile.models.ReserveTicketResponse;
import com.poizdui.mobile.models.Ticket;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class PassengerActivity extends AppCompatActivity {

    private String trainId;
    private String trainName;
    private String trainType;
    private String departure;
    private String arrival;
    private String duration;
    private double price;
    private String trainCarId;

    private int seatNumber;
    private int wagonNumber;

    private EditText editPassengerName;
    private EditText editPassengerSurname;
    private EditText editPassengerEmail;

    private String fromStation;
    private String toStation;
    private String date;



    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_passenger);

        trainId = getIntent().getStringExtra("trainId");
        trainName = getIntent().getStringExtra("trainName");
        trainType = getIntent().getStringExtra("trainType");
        trainCarId = getIntent().getStringExtra("trainCarId");
        departure = getIntent().getStringExtra("departure");
        arrival = getIntent().getStringExtra("arrival");
        duration = getIntent().getStringExtra("duration");
        price = getIntent().getDoubleExtra("price", 0);

        seatNumber = getIntent().getIntExtra("seatNumber", -1);
        wagonNumber = getIntent().getIntExtra("wagonNumber", -1);

        fromStation = getIntent().getStringExtra("from");
        toStation = getIntent().getStringExtra("to");
        date = getIntent().getStringExtra("date");

        TextView textPassengerSeat = findViewById(R.id.textPassengerSeat);
        Button buttonPayment = findViewById(R.id.buttonGoPayment);

        editPassengerName = findViewById(R.id.editPassengerName);
        editPassengerSurname = findViewById(R.id.editPassengerSurname);
        editPassengerEmail = findViewById(R.id.editPassengerEmail);

        TextView textPassengerRoute = findViewById(R.id.textPassengerRoute);
        TextView textPassengerTrain = findViewById(R.id.textPassengerTrain);
        TextView textPassengerDate = findViewById(R.id.textPassengerDate);
        TextView textPassengerPrice = findViewById(R.id.textPassengerPrice);
        textPassengerRoute.setText(fromStation + " → " + toStation);
        textPassengerTrain.setText(trainName + " · " + trainType);
        textPassengerDate.setText(date);
        textPassengerPrice.setText((int) price + "₴");

        if (seatNumber != -1) {
            textPassengerSeat.setText("Місце " + seatNumber);
        }

        buttonPayment.setOnClickListener(v -> reserveTicket());
    }

    private void reserveTicket() {
        String name = editPassengerName.getText().toString().trim();
        String surname = editPassengerSurname.getText().toString().trim();
        String email = editPassengerEmail.getText().toString().trim();

        if (name.isEmpty()) {
            editPassengerName.setError("Введіть ім'я");
            return;
        }

        if (surname.isEmpty()) {
            editPassengerSurname.setError("Введіть прізвище");
            return;
        }

        if (email.isEmpty()) {
            editPassengerEmail.setError("Введіть email");
            return;
        }

        if (trainId == null || trainCarId == null || seatNumber == -1) {
            Toast.makeText(this, "Не всі дані квитка передано", Toast.LENGTH_SHORT).show();
            return;
        }

        ReserveTicketRequest request = new ReserveTicketRequest(
                name,
                surname,
                email,
                trainId,
                trainCarId,
                seatNumber,
                departure,
                price
        );

        ApiService apiService = RetrofitClient.getClient().create(ApiService.class);

        apiService.reserveTicket(request).enqueue(new Callback<ReserveTicketResponse>() {
            @Override
            public void onResponse(Call<ReserveTicketResponse> call, Response<ReserveTicketResponse> response) {
                if (response.isSuccessful() && response.body() != null) {
                    ReserveTicketResponse reserveResponse = response.body();

                    Intent intent = new Intent(
                            PassengerActivity.this,
                            PaymentActivity.class
                    );

                    intent.putExtra("ticketId", reserveResponse.ticketId);
                    intent.putExtra("payPalOrderId", reserveResponse.payPalOrderId);
                    intent.putExtra("ticketStatus", "Reserved");

                    intent.putExtra("trainId", trainId);
                    intent.putExtra("trainName", trainName);
                    intent.putExtra("trainType", trainType);
                    intent.putExtra("departure", departure);
                    intent.putExtra("arrival", arrival);
                    intent.putExtra("duration", duration);
                    intent.putExtra("price", price);

                    intent.putExtra("seatNumber", seatNumber);
                    intent.putExtra("wagonNumber", wagonNumber);

                    intent.putExtra("passengerName", name);
                    intent.putExtra("passengerSurname", surname);
                    intent.putExtra("passengerEmail", email);

                    intent.putExtra("from", fromStation);
                    intent.putExtra("to", toStation);
                    intent.putExtra("date", date);


                    startActivity(intent);
                } else {
                    Toast.makeText(
                            PassengerActivity.this,
                            "Не вдалося зарезервувати квиток",
                            Toast.LENGTH_SHORT
                    ).show();
                }
            }

            @Override
            public void onFailure(Call<ReserveTicketResponse> call, Throwable t) {

            }
        });
}}