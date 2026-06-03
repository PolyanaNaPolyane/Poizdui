package com.poizdui.mobile.models;

import java.util.List;

public class AiChatRequest {
    public String message;
    public List<AiMessage> history;

    public AiChatRequest(String message, List<AiMessage> history) {
        this.message = message;
        this.history = history;
    }
}