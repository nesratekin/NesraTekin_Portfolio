using DataAccessLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace NesraTekin_Portfolio.Infrastructure
{
    /// <summary>
    /// Tek seferlik içerik aktarımı. Uzak SQL bağlantısı olmayan paylaşımlı hostinglerde yerel veritabanındaki
    /// içeriği sunucuya taşımak için kullanılır.
    ///
    /// Uygulama açılışında <c>DataImport:Path</c> (varsayılan: App_Data/import/content-import.sql) dosyası varsa
    /// tek bir işlem (transaction) içinde çalıştırılır. Ardından dosyanın adı <c>.done-zamandamgası</c> eklenerek
    /// değiştirilir; böylece bir sonraki açılışta tekrar çalışmaz. Hata olursa hiçbir değişiklik kalıcı olmaz ve
    /// dosya <c>.failed-zamandamgası</c> olarak işaretlenir.
    ///
    /// Güvenlik: App_Data web üzerinden sunulmaz. Dosyayı yalnızca hosting dosya erişimi olan biri koyabilir.
    /// </summary>
    public static class ContentImporter
    {
        public const string DefaultRelativePath = "App_Data/import/content-import.sql";

        public static async Task ImportPendingContentAsync(this WebApplication app)
        {
            var configured = app.Configuration["DataImport:Path"];
            var path = string.IsNullOrWhiteSpace(configured)
                ? Path.Combine(app.Environment.ContentRootPath, DefaultRelativePath)
                : Path.GetFullPath(configured, app.Environment.ContentRootPath);

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<Context>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("ContentImporter");
            await ImportIfPresentAsync(context, path, logger);
        }

        /// <returns>Dosya bulunup başarıyla çalıştırıldıysa true.</returns>
        public static async Task<bool> ImportIfPresentAsync(Context context, string path, ILogger logger, CancellationToken cancellationToken = default)
        {
            if (!File.Exists(path))
                return false;

            var stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var sql = await File.ReadAllTextAsync(path, cancellationToken);
            logger.LogInformation("İçerik aktarım dosyası bulundu, çalıştırılıyor: {Path}", path);

            try
            {
                // Tek komut, tek transaction: GO ayırıcısı kullanılmaz. Parametre/format işlemi yapılmaması için
                // EF'in ExecuteSqlRaw'ı yerine doğrudan ADO.NET komutu kullanılır.
                var strategy = context.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                    var connection = context.Database.GetDbConnection();
                    await using var command = connection.CreateCommand();
                    command.Transaction = transaction.GetDbTransaction();
                    command.CommandText = sql;
                    command.CommandTimeout = 120;
                    await command.ExecuteNonQueryAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "İçerik aktarımı başarısız oldu; hiçbir değişiklik uygulanmadı. Dosya: {Path}", path);
                TryRename(path, $"{path}.failed-{stamp}", logger);
                return false;
            }

            TryRename(path, $"{path}.done-{stamp}", logger);
            logger.LogInformation("İçerik aktarımı tamamlandı.");
            return true;
        }

        private static void TryRename(string from, string to, ILogger logger)
        {
            try
            {
                File.Move(from, to);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Aktarım dosyasının adı değiştirilemedi; lütfen elle silin: {Path}", from);
            }
        }
    }
}
