/* =====================================================================
   04_Backup.sql
   Nerede çalıştırılır : SSMS → localhost → New Query
   Ne yapar           : NesraTekinPortfolioDb'nin tam yedeğini tarih-saat damgalı bir .bak
                        dosyasına alır. Mevcut verilere DOKUNMAZ.

   Yedek klasörü SQL Server servis hesabının yazabileceği bir klasör olmalıdır.
   Varsayılan olarak SQL Server'ın kendi Backup klasörü kullanılır.
   Ayrıca yüklenen dosyaları (App_Data\uploads klasörü) ayrıca kopyalamayı unutmayın.
   ===================================================================== */

DECLARE @backupDir nvarchar(512) = CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(512));
-- İsterseniz sabit bir klasör kullanın (klasör önceden oluşturulmuş olmalı):
-- SET @backupDir = N'C:\SqlBackups';

DECLARE @file nvarchar(1024) = @backupDir + N'\NesraTekinPortfolioDb_' +
    FORMAT(SYSDATETIME(), 'yyyyMMdd_HHmmss') + N'.bak';

BACKUP DATABASE [NesraTekinPortfolioDb]
    TO DISK = @file
    WITH INIT, CHECKSUM, STATS = 10,   -- Express dışındaki sürümlerde COMPRESSION da eklenebilir
         NAME = N'NesraTekinPortfolioDb tam yedek';

PRINT N'Yedek alındı: ' + @file;

-- Yedeğin okunabilir olduğunu doğrula
RESTORE VERIFYONLY FROM DISK = @file WITH CHECKSUM;
GO
