/* =====================================================================
   05_Restore.sql
   Nerede çalıştırılır : SSMS → localhost → New Query
   Ne yapar           : Bir .bak yedeğini NesraTekinPortfolioDb olarak GERİ YÜKLER.

   !!! DİKKAT: Bu işlem mevcut NesraTekinPortfolioDb'deki tüm verilerin yerine yedekteki
   verileri koyar. Çalıştırmadan önce 04_Backup.sql ile güncel bir yedek alın.

   Adımlar:
     1) @file değişkenine geri yüklenecek .bak dosyasının tam yolunu yazın.
     2) Önce yalnızca "1. ADIM" bölümünü çalıştırıp yedeğin içeriğini kontrol edin.
     3) Uygulamayı durdurun (Visual Studio'da Stop / IIS'te App Pool Stop).
     4) "2. ADIM" bölümünün başındaki /* ve */ işaretlerini kaldırıp çalıştırın.
   ===================================================================== */

DECLARE @file nvarchar(1024) = N'C:\SqlBackups\NesraTekinPortfolioDb_YYYYMMDD_HHMMSS.bak';

-- 1. ADIM: Yedekte neler var? (değişiklik yapmaz)
RESTORE HEADERONLY FROM DISK = @file;
RESTORE FILELISTONLY FROM DISK = @file;

/* 2. ADIM: Geri yükleme (yorum işaretlerini kaldırarak çalıştırın)

USE [master];
ALTER DATABASE [NesraTekinPortfolioDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE [NesraTekinPortfolioDb]
    FROM DISK = @file
    WITH REPLACE, RECOVERY, STATS = 10;

ALTER DATABASE [NesraTekinPortfolioDb] SET MULTI_USER;
PRINT N'Geri yükleme tamamlandı.';

*/
GO
