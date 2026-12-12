/* =====================================================================
   03_CreateAppLogin_Production.sql   (İSTEĞE BAĞLI – yalnızca kendi sunucunuz / VPS için)
   Nerede çalıştırılır : SSMS → sunucuya sysadmin olarak bağlanın → New Query
   Ne yapar           : Uygulamanın kullanacağı, yalnızca bu veritabanında yetkili
                        bir SQL kullanıcısı oluşturur (sa kullanıcısı ile bağlanmayın).

   Paylaşımlı hosting kullanıyorsanız bu scripte gerek YOKTUR; hosting panelinden
   veritabanı ve kullanıcı oluşturulur.

   ÇALIŞTIRMADAN ÖNCE: 'BURAYA-GUCLU-BIR-SIFRE-YAZIN' kısmını değiştirin.
   Şifreyi bu dosyaya kaydedip kaynak koda (git) eklemeyin.
   ===================================================================== */

USE [master];
GO
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'portfolio_app')
BEGIN
    CREATE LOGIN [portfolio_app] WITH PASSWORD = N'BURAYA-GUCLU-BIR-SIFRE-YAZIN', CHECK_POLICY = ON;
END
GO

USE [NesraTekinPortfolioDb];
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'portfolio_app')
BEGIN
    CREATE USER [portfolio_app] FOR LOGIN [portfolio_app];
END
GO

-- Okuma / yazma
ALTER ROLE [db_datareader] ADD MEMBER [portfolio_app];
ALTER ROLE [db_datawriter] ADD MEMBER [portfolio_app];
-- Uygulama açılışta migration uygulayacaksa (ApplyMigrationsOnStartup = true) tablo değiştirme yetkisi gerekir:
ALTER ROLE [db_ddladmin] ADD MEMBER [portfolio_app];
GO

/* Connection string örneği (ortam değişkeni olarak tanımlayın):
   Server=SUNUCU;Database=NesraTekinPortfolioDb;User Id=portfolio_app;Password=...;Encrypt=True;TrustServerCertificate=True
*/
