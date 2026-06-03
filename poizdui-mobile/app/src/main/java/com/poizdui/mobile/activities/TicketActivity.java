package com.poizdui.mobile.activities;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;
import android.widget.TextView;

import androidx.appcompat.app.AppCompatActivity;

import com.poizdui.mobile.R;

public class TicketActivity extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_ticket);

        String ticketId = getIntent().getStringExtra("ticketId");
        String ticketStatus = getIntent().getStringExtra("ticketStatus");

        String trainName = getIntent().getStringExtra("trainName");
        String trainType = getIntent().getStringExtra("trainType");

        String passengerName = getIntent().getStringExtra("passengerName");
        String passengerSurname = getIntent().getStringExtra("passengerSurname");
        String passengerEmail = getIntent().getStringExtra("passengerEmail");

        int seatNumber = getIntent().getIntExtra("seatNumber", -1);
        int wagonNumber = getIntent().getIntExtra("wagonNumber", -1);
        String route = getIntent().getStringExtra("route");

        String date = getIntent().getStringExtra("date");
        String departure = getIntent().getStringExtra("departure");
        String arrival = getIntent().getStringExtra("arrival");

        TextView textTicketId = findViewById(R.id.textTicketId);
        TextView textTicketTrain = findViewById(R.id.textTicketTrain);
        TextView textTicketRoute = findViewById(R.id.textTicketRoute);
        TextView textTicketSeat = findViewById(R.id.textTicketSeat);
        TextView textTicketPassenger = findViewById(R.id.textTicketPassenger);
        TextView textTicketStatus = findViewById(R.id.textTicketStatus);
        TextView textTicketDateTime = findViewById(R.id.textTicketDateTime);

        Button buttonBackHome = findViewById(R.id.buttonBackHome);
        Button buttonMyTickets = findViewById(R.id.buttonMyTickets);






        if (ticketId != null && !ticketId.isEmpty()) {
            textTicketId.setText("№ " + ticketId);
        }

        if (route != null && !route.isEmpty()) {
            textTicketRoute.setText(route);
        }

        if (date != null) {

            String depTime = departure;
            String arrTime = arrival;

            if (departure != null && departure.length() >= 16) {
                depTime = departure.substring(11, 16);
            }

            if (arrival != null && arrival.length() >= 16) {
                arrTime = arrival.substring(11, 16);
            }

            textTicketDateTime.setText(
                    date + ", " + depTime + " - " + arrTime
            );
        }

        if (trainName != null) {
            textTicketTrain.setText(trainName + " · " + trainType);
        }

        if (seatNumber != -1 && wagonNumber != -1) {
            textTicketSeat.setText(
                    "Вагон " + wagonNumber + ", місце " + seatNumber
            );
        }

        if (passengerName != null && passengerSurname != null) {
            textTicketPassenger.setText(
                    passengerName + " " + passengerSurname
            );
        }

        if (ticketStatus != null) {
            textTicketStatus.setText(ticketStatus);
        }

        buttonBackHome.setOnClickListener(v -> {
            Intent intent = new Intent(
                    TicketActivity.this,
                    MainActivity.class
            );
            startActivity(intent);
        });

        buttonMyTickets.setOnClickListener(v -> {
            Intent intent = new Intent(
                    TicketActivity.this,
                    MyTicketsActivity.class
            );
            startActivity(intent);
        });
    }
}