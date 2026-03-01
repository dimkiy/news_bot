using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class BotCore : BackgroundService
{
    private readonly List<INewsSource> _newsSources;
    private readonly KeywordFilter _filter;
    private readonly TelegramService _telegram;
    private readonly DatabaseService _database;
    private readonly ILogger<BotCore> _logger;
    private readonly TimeSpan _checkInterval;

    public BotCore(
        IEnumerable<INewsSource> newsSources,
        KeywordFilter filter,
        TelegramService telegram,
        DatabaseService database,
        ILogger<BotCore> logger)
    {
        _newsSources = newsSources.ToList();
        _filter = filter;
        _telegram = telegram;
        _database = database;
        _logger = logger;
        _checkInterval = TimeSpan.FromMinutes(2);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Бот запущен и начинает работу...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAllSources();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при проверке источников");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task CheckAllSources()
    {
        foreach (var source in _newsSources)
        {
            _logger.LogInformation($"Проверка источника: {source.SourceName}");

            try
            {
                var news = await source.FetchLatestNewsAsync();

                foreach (var item in news)
                {
                    if (_database.IsNewsSent(item.Url))
                        continue;

                    if (_filter.IsImportant(item))
                    {
                        await _telegram.SendNewsAsync(item);
                        _database.MarkAsSent(item.Url);
                        await Task.Delay(1000);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при обработке {source.SourceName}");
            }
        }
    }
}