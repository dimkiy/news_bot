using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

class Program
{
    static async Task Main(string[] args)
    {
        const string telegramToken = "8468200290:AAFkcwfrj0HXB38WjEau_Hwd_LSmvg4QEUA";  //токен бота телеграмм (через @BotFather)
        const string channelId = "@testdimkiy";  // Твой канал

        var builder = Host.CreateDefaultBuilder(args);

        builder.ConfigureServices((context, services) =>
        {
            services.AddHttpClient();

            services.AddSingleton(new TelegramService(telegramToken, channelId));

            services.AddSingleton<DatabaseService>();

            services.AddSingleton<KeywordFilter>();

            services.AddHttpClient("coindesk");
            services.AddTransient<INewsSource>(sp =>
                new RssNewsSource(
                    sp.GetRequiredService<IHttpClientFactory>().CreateClient("coindesk"),
                    "CoinDesk",
                    "https://www.coindesk.com/arc/outboundfeeds/rss/"
                ));

            services.AddHttpClient("cointelegraph");
            services.AddTransient<INewsSource>(sp =>
                new RssNewsSource(
                    sp.GetRequiredService<IHttpClientFactory>().CreateClient("cointelegraph"),
                    "CoinTelegraph",
                    "https://cointelegraph.com/rss"
                ));

            services.AddHttpClient("bitsmedia");
            services.AddTransient<INewsSource>(sp =>
                new RssNewsSource(
                    sp.GetRequiredService<IHttpClientFactory>().CreateClient("bitsmedia"),
                    "Bits.media",
                    "https://bits.media/rss/"
                ));

            services.AddHostedService<BotCore>();
        });

        builder.ConfigureLogging(logging =>
        {
            logging.AddConsole();
            logging.SetMinimumLevel(LogLevel.Information);
        });

        var host = builder.Build();
        await host.RunAsync();
    }
}