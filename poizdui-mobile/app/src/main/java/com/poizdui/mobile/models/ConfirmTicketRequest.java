package com.poizdui.mobile.models;

public class ConfirmTicketRequest {
    public String payPalOrderId;

    public ConfirmTicketRequest(String payPalOrderId) {
        this.payPalOrderId = payPalOrderId;
    }
}