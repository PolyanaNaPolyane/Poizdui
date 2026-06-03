import { Component, ElementRef, ViewChild, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChatApiService, ChatMessage } from '../../services/chat-api.service';

@Component({
  selector: 'app-ai-assistant',
  templateUrl: './ai-assistant.html',
  styleUrl: './ai-assistant.scss',
  imports: [FormsModule],
})
export class AiAssistantComponent {
  @ViewChild('messagesEnd') private messagesEnd!: ElementRef<HTMLDivElement>;

  private chatApi = inject(ChatApiService);

  isOpen = false;
  input = '';
  loading = false;
  messages: ChatMessage[] = [];

  toggle(): void {
    this.isOpen = !this.isOpen;
  }

  send(): void {
    const text = this.input.trim();
    if (!text || this.loading) return;

    this.messages.push({ role: 'user', content: text });
    this.input = '';
    this.loading = true;
    this.scrollToBottom();

    const history = this.messages.slice(0, -1);

    this.chatApi.chat(text, history).subscribe({
      next: res => {
        this.messages.push({ role: 'assistant', content: res.reply });
        this.loading = false;
        this.scrollToBottom();
      },
      error: () => {
        this.messages.push({ role: 'assistant', content: 'Виникла помилка. Спробуйте ще раз.' });
        this.loading = false;
        this.scrollToBottom();
      },
    });
  }

  private scrollToBottom(): void {
    setTimeout(() => this.messagesEnd?.nativeElement.scrollIntoView({ behavior: 'smooth' }), 50);
  }
}
