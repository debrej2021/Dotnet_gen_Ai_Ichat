using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using ChatAppAI.Services;

// Load configuration
var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string model = config["ModelName"]!;
string key = config["OpenAIKey"]!;

// Initialize OpenAI client
var openAiClient = new OpenAIClient(key);

// Chat client
IChatClient chatClient =
    openAiClient.GetChatClient(model).AsIChatClient();

// Embedding client
var embeddingClient =
    openAiClient.GetEmbeddingClient("text-embedding-3-small");

// Services
var chatService = new ChatService(chatClient);
var embeddingService = new EmbeddingService(embeddingClient);
var knowledgeBase = new KnowledgeBase();

// 🔥 Seed knowledge base
await knowledgeBase.AddAsync("Nandi Hills is a popular sunrise trek near Bangalore.", embeddingService);
await knowledgeBase.AddAsync("Skandagiri offers a night trek experience with scenic views.", embeddingService);
await knowledgeBase.AddAsync("Savandurga is one of the largest monolith hills in Asia.", embeddingService);
await knowledgeBase.AddAsync("Coorg has beautiful forest trails and coffee plantations.", embeddingService);

// Conversation memory
var conversationHistory = new List<ChatMessage>();

Console.WriteLine("AI Assistant with Knowledge Base Started. Type 'exit' to quit.\n");

while (true)
{
    Console.Write("You: ");
    string? userPrompt = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userPrompt))
        continue;

    if (userPrompt.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    // 🔥 Step 1: Convert query to embedding
    // Generate embedding
var queryEmbedding = await embeddingService.GenerateEmbeddingAsync(userPrompt);

// Search KB
var relevantData = knowledgeBase.Search(queryEmbedding, embeddingService);

// Decide prompt strategy
string enrichedPrompt;

if (relevantData.Count == 0)
{
    // 🔥 FALLBACK → pure LLM
    enrichedPrompt = userPrompt;
}
else
{
   // 🔥 RAG → inject context
    string context = string.Join("\n", relevantData);

    enrichedPrompt = $"""
Use the following context ONLY if it is relevant.

If not relevant, answer using your own knowledge.

Context:
{context}

User question:
{userPrompt}
""";

}

Console.WriteLine("\nAI: ");

var response = await chatService.GetResponseAsync(
    conversationHistory,
    enrichedPrompt);

// Save history
conversationHistory.Add(new ChatMessage(ChatRole.User, userPrompt));
conversationHistory.Add(new ChatMessage(ChatRole.Assistant, response));

// Console.WriteLine("\n");
// Console.WriteLine("\n");
}