package com.poizdui.mobile.activities;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;

import androidx.appcompat.app.AppCompatActivity;

import com.poizdui.mobile.R;

public class MyTicketsActivity extends AppCompatActivity {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_my_tickets);

        Button buttonOpenQr = findViewById(R.id.buttonOpenQr);
        Button buttonBackHome = findViewById(R.id.buttonBackHomeTickets);

        buttonOpenQr.setOnClickListener(v -> {
            Intent intent = new Intent(MyTicketsActivity.this, TicketActivity.class);
            intent.putExtra("seatNumber", "12");
            startActivity(intent);
        });

        buttonBackHome.setOnClickListener(v -> {
            Intent intent = new Intent(MyTicketsActivity.this, MainActivity.class);
            startActivity(intent);
        });
    }
}