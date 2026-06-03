package com.poizdui.mobile.models;

public class ReserveTicketRequest {
    public String firstName;
    public String lastName;
    public String email;
    public String trainId;
    public String trainCarId;
    public int seatNumber;
    public String departureAt;
    public double price;

    public ReserveTicketRequest(
            String firstName,
            String lastName,
            String email,
            String trainId,
            String trainCarId,
            int seatNumber,
            String departureAt,
            double price
    ) {
        this.firstName = firstName;
        this.lastName = lastName;
        this.email = email;
        this.trainId = trainId;
        this.trainCarId = trainCarId;
        this.seatNumber = seatNumber;
        this.departureAt = departureAt;
        this.price = price;
    }
}