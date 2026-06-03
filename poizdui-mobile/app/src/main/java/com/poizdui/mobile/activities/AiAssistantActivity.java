package com.poizdui.mobile.activities;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.PopupMenu;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.poizdui.mobile.R;
import com.poizdui.mobile.api.ApiService;
import com.poizdui.mobile.api.RetrofitClient;
import com.poizdui.mobile.models.AiChatRequest;
import com.poizdui.mobile.models.AiChatResponse;
import com.poizdui.mobile.models.AiMessage;

import java.util.ArrayList;
import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class AiAssistantActivity extends AppCompatActivity {

    private EditText editAiQuestion;
    private TextView textAiAnswer;
    private Button buttonAskAi;

    private final List<AiMessage> history = new ArrayList<>();

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_ai_assistant);

        editAiQuestion = findViewById(R.id.editAiQuestion);
        textAiAnswer = findViewById(R.id.textAiAnswer);
        buttonAskAi = findViewById(R.id.buttonAskAi);

        buttonAskAi.setOnClickListener(v -> askAi());

        TextView buttonBurgerMenu = findViewById(R.id.buttonBurgerMenu);

        buttonBurgerMenu.setOnClickListener(v -> {
            PopupMenu popupMenu = new PopupMenu(AiAssistantActivity.this, buttonBurgerMenu);

            popupMenu.getMenu().add("На головну");
            popupMenu.getMenu().add("Пошук квитків");
            popupMenu.getMenu().add("Сайт");

            popupMenu.setOnMenuItemClickListener(item -> {
                String title = item.getTitle().toString();

                if (title.equals("На головну")) {
                    Intent intent = new Intent(AiAssistantActivity.this, MainActivity.class);
                    startActivity(intent);
                }

                if (title.equals("Пошук квитків")) {
                    Intent intent = new Intent(AiAssistantActivity.this, MainActivity.class);
                    startActivity(intent);
                }

                return true;
            });

            popupMenu.show();
        });
    }

    private void askAi() {
        String question = editAiQuestion.getText().toString().trim();

        if (question.isEmpty()) {
            editAiQuestion.setError("Введіть питання");
            return;
        }

        textAiAnswer.setText("AI-помічник думає...");
        buttonAskAi.setEnabled(false);

        AiChatRequest request = new AiChatRequest(
                question,
                history
        );

        ApiService apiService =
                RetrofitClient.getClient().create(ApiService.class);

        apiService.chatWithAssistant(request)
                .enqueue(new Callback<AiChatResponse>() {
                    @Override
                    public void onResponse(
                            Call<AiChatResponse> call,
                            Response<AiChatResponse> response
                    ) {
                        buttonAskAi.setEnabled(true);

                        if (response.isSuccessful() && response.body() != null) {
                            AiChatResponse aiResponse = response.body();

                            String answer = aiResponse.response;

                            if (answer == null) {
                                answer = aiResponse.answer;
                            }

                            if (answer == null) {
                                answer = aiResponse.message;
                            }

                            if (answer == null) {
                                answer = "AI-помічник не повернув відповідь";
                            }

                            textAiAnswer.setText(answer);

                            history.add(new AiMessage("user", question));
                            history.add(new AiMessage("assistant", answer));

                            editAiQuestion.setText("");

                        } else {
                            textAiAnswer.setText("Не вдалося отримати відповідь від AI-помічника");
                        }
                    }

                    @Override
                    public void onFailure(
                            Call<AiChatResponse> call,
                            Throwable t
                    ) {
                        buttonAskAi.setEnabled(true);

                        textAiAnswer.setText(
                                "AI API error: " + t.getMessage()
                        );
                    }
                });
    }
}