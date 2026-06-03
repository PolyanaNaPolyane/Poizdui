package com.poizdui.mobile.models;

import com.google.gson.annotations.SerializedName;

public class Seat {

    @SerializedName("number")
    public int number;

    @SerializedName("isOccupied")
    public boolean isOccupied;
}