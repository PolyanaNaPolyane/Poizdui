package com.poizdui.mobile.adapters;

import android.content.Intent;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.poizdui.mobile.R;
import com.poizdui.mobile.activities.SeatsActivity;
import com.poizdui.mobile.models.TrainSearchResult;

import java.util.List;

public class TrainAdapter extends RecyclerView.Adapter<TrainAdapter.TrainViewHolder> {

    private final List<TrainSearchResult> trains;
    private final String from;
    private final String to;
    private final String date;

    public TrainAdapter(
            List<TrainSearchResult> trains,
            String from,
            String to,
            String date
    ) {
        this.trains = trains;
        this.from = from;
        this.to = to;
        this.date = date;
    }

    @NonNull
    @Override
    public TrainViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View view = LayoutInflater.from(parent.getContext())
                .inflate(R.layout.item_train, parent, false);

        return new TrainViewHolder(view);
    }

    @Override
    public void onBindViewHolder(@NonNull TrainViewHolder holder, int position) {
        TrainSearchResult train = trains.get(position);

        holder.textTrainName.setText(train.name);
        holder.textTrainType.setText("Тип поїзда: " + train.type);
        holder.textTrainTime.setText(train.departure + " — " + train.arrival);
        holder.textTrainSeats.setText("Доступність місць: " + train.availableSeats + " місць");
        holder.textTrainDuration.setText(train.duration);
        holder.textTrainPrice.setText((int) train.price + "₴");

        holder.buttonChooseSeat.setOnClickListener(v -> {
            Intent intent = new Intent(v.getContext(), SeatsActivity.class);

            intent.putExtra("trainId", train.id);
            intent.putExtra("trainName", train.name);
            intent.putExtra("trainType", train.type);
            intent.putExtra("departure", train.departure);
            intent.putExtra("arrival", train.arrival);
            intent.putExtra("duration", train.duration);
            intent.putExtra("availableSeats", train.availableSeats);
            intent.putExtra("price", train.price);

            intent.putExtra("from", from);
            intent.putExtra("to", to);
            intent.putExtra("date", date);

            v.getContext().startActivity(intent);
        });
    }

    @Override
    public int getItemCount() {
        return trains.size();
    }

    public static class TrainViewHolder extends RecyclerView.ViewHolder {

        TextView textTrainName;
        TextView textTrainType;
        TextView textTrainTime;
        TextView textTrainSeats;
        TextView textTrainDuration;
        TextView textTrainPrice;
        Button buttonChooseSeat;

        public TrainViewHolder(@NonNull View itemView) {
            super(itemView);

            textTrainName = itemView.findViewById(R.id.textTrainName);
            textTrainType = itemView.findViewById(R.id.textTrainType);
            textTrainTime = itemView.findViewById(R.id.textTrainTime);
            textTrainSeats = itemView.findViewById(R.id.textTrainSeats);
            textTrainDuration = itemView.findViewById(R.id.textTrainDuration);
            textTrainPrice = itemView.findViewById(R.id.textTrainPrice);
            buttonChooseSeat = itemView.findViewById(R.id.buttonChooseSeat);

        }
    }
}