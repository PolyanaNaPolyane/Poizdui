package com.poizdui.mobile.api;

import com.poizdui.mobile.models.ConfirmTicketRequest;
import com.poizdui.mobile.models.ReserveTicketResponse;
import com.poizdui.mobile.models.TrainSearchResult;

import java.util.List;

import retrofit2.Call;
import retrofit2.http.GET;
import retrofit2.http.Query;
import com.poizdui.mobile.models.Wagon;
import retrofit2.http.Path;

import com.poizdui.mobile.models.ReserveTicketRequest;
import com.poizdui.mobile.models.Ticket;
import com.poizdui.mobile.models.Station;
import retrofit2.http.Body;
import retrofit2.http.POST;

import com.poizdui.mobile.models.AiChatRequest;
import com.poizdui.mobile.models.AiChatResponse;

import retrofit2.http.Body;
import retrofit2.http.POST;

public interface ApiService {

    @GET("api/trains")
    Call<List<TrainSearchResult>> searchTrains(
            @Query("from") String from,
            @Query("to") String to,
            @Query("date") String date
    );

    @GET("api/trains/{id}/wagons")
    Call<List<Wagon>> getWagons(
            @Path("id") String trainId,
            @Query("date") String date
    );

    @POST("api/tickets/reserve")
    Call<ReserveTicketResponse> reserveTicket(@Body ReserveTicketRequest request);

    @POST("api/tickets/{ticketId}/confirm")
    Call<Ticket> confirmTicket(
            @Path("ticketId") String ticketId,
            @Body ConfirmTicketRequest request
    );

    @GET("api/stations")
    Call<List<Station>> searchStations(
            @Query("search") String search
    );

    @POST("api/Assistant/chat")
    Call<AiChatResponse> chatWithAssistant(
            @Body AiChatRequest request
    );
}