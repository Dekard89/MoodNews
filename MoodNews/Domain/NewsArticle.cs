namespace MoodNews.Domain
{
    public class NewsArticle
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string OriginalText { get; set; } = string.Empty;

        public string OriginalUrl { get; set; } = string.Empty;

        public DateTime PublishedAt { get; set; }

        public Dictionary<Mood, string> MoodText { get; set; } = new();
    }
}
