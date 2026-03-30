namespace ChatAppAI.Services
{
    public class KnowledgeItem
    {
        public string Content { get; set; } = "";
        public float[] Embedding { get; set; } = [];
    }

    public class KnowledgeBase
    {
        private readonly List<KnowledgeItem> _items = [];

        public async Task AddAsync(string content, EmbeddingService embeddingService)
        {
            var embedding = await embeddingService.GenerateEmbeddingAsync(content);

            _items.Add(new KnowledgeItem
            {
                Content = content,
                Embedding = embedding
            });
        }

        public List<string> Search(
            float[] queryEmbedding,
            EmbeddingService embeddingService,
            int top = 3,
            double threshold = 0.75)
        {
            return _items
                .Select(item => new
                {
                    item.Content,
                    Score = embeddingService.CosineSimilarity(queryEmbedding, item.Embedding)
                })
                .Where(x => x.Score >= threshold) // 🔥 KEY FIX
                .OrderByDescending(x => x.Score)
                .Take(top)
                .Select(x => x.Content)
                .ToList();
        }
    }
}