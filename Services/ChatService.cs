using Microsoft.Extensions.AI;

namespace ChatAppAI.Services
{
    public class ChatService
    {
        private readonly IChatClient _chatClient;

        private readonly List<ChatMessage> _baseContext =
        [
            new ChatMessage(ChatRole.System,
                """
If the question has multiple parts:
- Answer each part separately
- Keep answers clear and structured
""")
        ];

        public ChatService(IChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        public async Task<string> GetResponseAsync(
            List<ChatMessage> conversationHistory,
            string userPrompt)
        {
            var messages = new List<ChatMessage>();

            // Combine system + history + new prompt
            messages.AddRange(_baseContext);
            messages.AddRange(conversationHistory);
            messages.Add(new ChatMessage(ChatRole.User, userPrompt));

            string response = "";

            await foreach (var item in _chatClient.GetStreamingResponseAsync(messages))
            {
                Console.Write(item.Text);
                response += item.Text;
            }

            return response;
        }
    }
}