public interface INewsSource
{
    Task<List<NewsItem>> FetchLatestNewsAsync();
    string SourceName { get; }
}