using OpenAI.Embeddings;

namespace ChatAppAI.Services
{
    public class EmbeddingService
    {
        private readonly EmbeddingClient _embeddingClient;

        public EmbeddingService(EmbeddingClient embeddingClient)
        {
            _embeddingClient = embeddingClient;
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Input text cannot be empty.", nameof(text));

            OpenAIEmbedding embedding = await _embeddingClient.GenerateEmbeddingAsync(text);

            return embedding.ToFloats().ToArray();
        }

        public double CosineSimilarity(float[] v1, float[] v2)
        {
            if (v1 is null || v2 is null)
                throw new ArgumentNullException(v1 is null ? nameof(v1) : nameof(v2));

            if (v1.Length != v2.Length)
                throw new ArgumentException("Vectors must be of the same length.");

            double dot = 0;
            double mag1 = 0;
            double mag2 = 0;

            for (int i = 0; i < v1.Length; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += v1[i] * v1[i];
                mag2 += v2[i] * v2[i];
            }

            if (mag1 == 0 || mag2 == 0)
                return 0;

            return dot / (Math.Sqrt(mag1) * Math.Sqrt(mag2));
        }
    }
}