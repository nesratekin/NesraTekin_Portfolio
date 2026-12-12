using DataAccessLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NesraTekin_Portfolio.Infrastructure;
using NesraTekin_Portfolio.Tests.Infrastructure;

namespace NesraTekin_Portfolio.Tests
{
    /// <summary>Tek seferlik içerik aktarımı (App_Data/import/content-import.sql).</summary>
    public class ContentImporterTests : IClassFixture<PortfolioAppFactory>, IDisposable
    {
        private readonly PortfolioAppFactory _factory;
        private readonly string _dir = Path.Combine(Path.GetTempPath(), "nesratekin-import-tests", Guid.NewGuid().ToString("N"));

        public ContentImporterTests(PortfolioAppFactory factory)
        {
            _factory = factory;
            _ = factory.Server; // Uygulamayı (ve veritabanını) başlat.
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
        }

        [Fact]
        public async Task MissingFile_DoesNothing()
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<Context>();
            Assert.False(await ContentImporter.ImportIfPresentAsync(context, Path.Combine(_dir, "yok.sql"), NullLogger.Instance));
        }

        [Fact]
        public async Task ValidScript_IsAppliedOnce_AndFileIsMarkedDone()
        {
            var path = Path.Combine(_dir, "content-import.sql");
            await File.WriteAllTextAsync(path, """
                SET NOCOUNT ON;
                SET XACT_ABORT ON;
                DELETE FROM [dbo].[Skills] WHERE [SkillTitle] = N'Import Test Skill';
                INSERT INTO [dbo].[Skills] ([SkillTitle], [SkillValue], [SkillCategory], [DisplayOrder])
                VALUES (N'Import Test Skill', 50, N'Test {kategori}', 99);
                """);

            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<Context>();

            Assert.True(await ContentImporter.ImportIfPresentAsync(context, path, NullLogger.Instance));
            Assert.False(File.Exists(path));
            Assert.Single(Directory.GetFiles(_dir, "content-import.sql.done-*"));

            var skill = await context.Skills.AsNoTracking().SingleAsync(s => s.SkillTitle == "Import Test Skill");
            Assert.Equal("Test {kategori}", skill.SkillCategory);

            // Dosya artık yok: ikinci çağrı hiçbir şey yapmaz.
            Assert.False(await ContentImporter.ImportIfPresentAsync(context, path, NullLogger.Instance));
        }

        [Fact]
        public async Task FailingScript_RollsBackEverything_AndFileIsMarkedFailed()
        {
            var path = Path.Combine(_dir, "content-import.sql");
            await File.WriteAllTextAsync(path, """
                SET XACT_ABORT ON;
                INSERT INTO [dbo].[Skills] ([SkillTitle], [SkillValue], [SkillCategory], [DisplayOrder])
                VALUES (N'Rollback Test Skill', 50, N'Test', 99);
                DECLARE @sifir INT = 0;
                SELECT 1 / @sifir; -- çalışma anında hata: ilk INSERT geri alınmalı
                """);

            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<Context>();

            Assert.False(await ContentImporter.ImportIfPresentAsync(context, path, NullLogger.Instance));
            Assert.Single(Directory.GetFiles(_dir, "content-import.sql.failed-*"));
            Assert.False(await context.Skills.AnyAsync(s => s.SkillTitle == "Rollback Test Skill"));
        }
    }
}
