/* =====================================================================
   01_CreateDatabase.sql
   Nerede çalıştırılır : SQL Server Management Studio (SSMS) → localhost bağlantısı → New Query
   Ne yapar           : NesraTekinPortfolioDb veritabanını (yoksa) oluşturur.
   Güvenlidir         : Veritabanı zaten varsa hiçbir şeye dokunmaz, veri silmez.

   NOT: Uygulama ilk açılışta migration'ları kendisi de uygulayabilir
        (appsettings.json → Database:ApplyMigrationsOnStartup = true).
        Bu scriptler, kurulumu SSMS üzerinden elle yapmak isteyenler içindir.
   Sıra: 01_CreateDatabase.sql → 02_Schema_and_SeedData.sql
   ===================================================================== */

IF DB_ID(N'NesraTekinPortfolioDb') IS NULL
BEGIN
    CREATE DATABASE [NesraTekinPortfolioDb];
    PRINT N'NesraTekinPortfolioDb oluşturuldu.';
END
ELSE
BEGIN
    PRINT N'NesraTekinPortfolioDb zaten mevcut; değişiklik yapılmadı.';
END
GO

-- Kişisel site için önerilen kurtarma modeli: log dosyasının sürekli büyümesini engeller (veri silmez).
-- Tam yedekler 04_Backup.sql ile alınır.
ALTER DATABASE [NesraTekinPortfolioDb] SET RECOVERY SIMPLE;
GO

USE [NesraTekinPortfolioDb];
GO
PRINT N'Şimdi 02_Schema_and_SeedData.sql dosyasını bu veritabanında çalıştırın.';
GO
