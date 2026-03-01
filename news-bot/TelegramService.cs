using Telegram.Bot;
using Telegram.Bot.Types.Enums;

public class TelegramService
{
    private readonly TelegramBotClient _botClient;
    private readonly string _channelId;

    public TelegramService(string token, string channelId)
    {
        _botClient = new TelegramBotClient(token);
        _channelId = channelId;
    }

    public async Task SendNewsAsync(NewsItem news)
    {
        try
        {
            var importanceEmoji = GetImportanceEmoji(news.ImportanceScore);
            var message = $@"{importanceEmoji} <b>{HtmlEncode(news.Title)}</b>

📝 {HtmlEncode(news.Summary)}

🔥 Важность: {news.ImportanceScore}%
📰 Источник: {news.Source}
🕐 {news.PublishedAt:HH:mm dd.MM.yyyy}

🔗 <a href='{news.Url}'>Читать полностью</a>";

            await _botClient.SendTextMessageAsync(
                chatId: _channelId,
                text: message,
                parseMode: ParseMode.Html,
                disableWebPagePreview: false
            );

            Console.WriteLine($"✅ Отправлено: {news.Title}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка отправки: {ex.Message}");
        }
    }

    private string GetImportanceEmoji(double score)
    {
        return score switch
        {
            >= 90 => "🚨🚨🚨 СРОЧНО 🚨🚨🚨",
            >= 70 => "🔴 ВАЖНО",
            >= 50 => "🟡 Стоит внимания",
            _ => "ℹ️ Новость"
        };
    }

    private string HtmlEncode(string text)
    {
        return System.Net.WebUtility.HtmlEncode(text);
    }
}