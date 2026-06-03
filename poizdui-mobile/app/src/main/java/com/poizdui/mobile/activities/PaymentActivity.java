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
import com.poizdui.mobile.models.ConfirmTicketRequest;
import com.poizdui.mobile.models.Ticket;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class PaymentActivity extends AppCompatActivity {

    private String ticketId;

    private String trainName;
    private String trainType;
    private String departure;
    private String arrival;
    private String duration;

    private String passengerName;
    private String passengerSurname;
    private String passengerEmail;

    private double price;

    private int seatNumber;
    private int wagonNumber;
    private String payPalOrderId;

    private String fromStation;
    private String toStation;
    private String date;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_payment);

        ticketId = getIntent().getStringExtra("ticketId");

        trainName = getIntent().getStringExtra("trainName");
        trainType = getIntent().getStringExtra("trainType");
        departure = getIntent().getStringExtra("departure");
        arrival = getIntent().getStringExtra("arrival");
        duration = getIntent().getStringExtra("duration");

        passengerName = getIntent().getStringExtra("passengerName");
        passengerSurname = getIntent().getStringExtra("passengerSurname");
        passengerEmail = getIntent().getStringExtra("passengerEmail");

        price = getIntent().getDoubleExtra("price", 0);

        seatNumber = getIntent().getIntExtra("seatNumber", -1);
        wagonNumber = getIntent().getIntExtra("wagonNumber", -1);

        payPalOrderId = getIntent().getStringExtra("payPalOrderId");

        fromStation = getIntent().getStringExtra("from");
        toStation = getIntent().getStringExtra("to");
        date = getIntent().getStringExtra("date");

        TextView textPaymentSeat = findViewById(R.id.textPaymentSeat);
        TextView textPaymentRoute = findViewById(R.id.textPaymentRoute);
        TextView textPaymentTrain = findViewById(R.id.textPaymentTrain);
        TextView textPaymentDateTime = findViewById(R.id.textPaymentDateTime);
        TextView textPaymentPrice = findViewById(R.id.textPaymentPrice);

        Button buttonPay = findViewById(R.id.buttonPay);

        textPaymentRoute.setText(
                fromStation + " → " + toStation
        );

        textPaymentTrain.setText(
                trainName + " · " + trainType
        );

        if (seatNumber != -1) {

            textPaymentSeat.setText(
                    "Вагон " +
                            wagonNumber +
                            ", місце " +
                            seatNumber
            );
        }

        String depTime = departure;
        String arrTime = arrival;

        if (departure != null && departure.length() >= 16) {
            depTime = departure.substring(11, 16);
        }

        if (arrival != null && arrival.length() >= 16) {
            arrTime = arrival.substring(11, 16);
        }

        textPaymentDateTime.setText(
                date + ", " + depTime + " - " + arrTime
        );

        textPaymentPrice.setText(
                (int) price + "₴"
        );

        buttonPay.setOnClickListener(v -> confirmTicket());
    }

    private void confirmTicket() {

        if (ticketId == null || ticketId.isEmpty()) {

            Toast.makeText(
                    this,
                    "Ticket ID відсутній",
                    Toast.LENGTH_SHORT
            ).show();

            return;
        }

        ApiService apiService =
                RetrofitClient.getClient().create(ApiService.class);


        Toast.makeText(this, "ticketId=" + ticketId, Toast.LENGTH_LONG).show();

        ConfirmTicketRequest request =
                new ConfirmTicketRequest(payPalOrderId);

        apiService.confirmTicket(
                        ticketId,
                        request
                )
                .enqueue(new Callback<Ticket>() {

                    @Override
                    public void onResponse(
                            Call<Ticket> call,
                            Response<Ticket> response
                    ) {

                        if (response.isSuccessful()
                                && response.body() != null) {

                            Ticket confirmedTicket =
                                    response.body();

                            Intent intent = new Intent(
                                    PaymentActivity.this,
                                    TicketActivity.class
                            );

                            intent.putExtra(
                                    "ticketId",
                                    confirmedTicket.id
                            );

                            intent.putExtra(
                                    "ticketStatus",
                                    confirmedTicket.status
                            );

                            intent.putExtra(
                                    "trainName",
                                    trainName
                            );

                            intent.putExtra(
                                    "trainType",
                                    trainType
                            );

                            intent.putExtra(
                                    "departure",
                                    departure
                            );

                            intent.putExtra(
                                    "arrival",
                                    arrival
                            );

                            intent.putExtra(
                                    "duration",
                                    duration
                            );

                            intent.putExtra(
                                    "route",
                                    fromStation + " → " + toStation
                            );

                            intent.putExtra("date", date);
                            intent.putExtra("departure", departure);
                            intent.putExtra("arrival", arrival);

                            intent.putExtra(
                                    "seatNumber",
                                    seatNumber
                            );

                            intent.putExtra(
                                    "wagonNumber",
                                    wagonNumber
                            );

                            intent.putExtra(
                                    "passengerName",
                                    passengerName
                            );

                            intent.putExtra(
                                    "passengerSurname",
                                    passengerSurname
                            );

                            intent.putExtra(
                                    "passengerEmail",
                                    passengerEmail
                            );

                            intent.putExtra(
                                    "price",
                                    price
                            );

                            startActivity(intent);

                        } else {

                            try {
                                String error = response.errorBody() != null
                                        ? response.errorBody().string()
                                        : "";

                                Toast.makeText(
                                        PaymentActivity.this,
                                        "Confirm error: " + response.code() + " " + error,
                                        Toast.LENGTH_LONG
                                ).show();

                            } catch (Exception e) {
                                Toast.makeText(
                                        PaymentActivity.this,
                                        "Confirm error: " + response.code(),
                                        Toast.LENGTH_LONG
                                ).show();
                            }
                        }
                    }

                    @Override
                    public void onFailure(
                            Call<Ticket> call,
                            Throwable t
                    ) {

                        Toast.makeText(
                                PaymentActivity.this,
                                "Confirm API error: " + t.getMessage(),
                                Toast.LENGTH_LONG
                        ).show();
                    }
                });
    }
}