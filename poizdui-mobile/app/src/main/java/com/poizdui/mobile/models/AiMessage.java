package com.poizdui.mobile.models;

public class AiMessage {
    public String role;
    public String content;

    public AiMessage(String role, String content) {
        this.role = role;
        this.content = content;
    }
}