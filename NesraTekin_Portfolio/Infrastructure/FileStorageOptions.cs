namespace NesraTekin_Portfolio.Infrastructure
{
    /// <summary>appsettings.json → "FileStorage" bölümü.</summary>
    public class FileStorageOptions
    {
        public const string SectionName = "FileStorage";

        /// <summary>
        /// Yüklenen dosyaların fiziksel klasörü. Göreli yol uygulama klasörüne göre çözülür.
        /// Varsayılan App_Data/uploads: uygulama güncellenirken (publish) silinmez.
        /// </summary>
        public string RootPath { get; set; } = "App_Data/uploads";

        /// <summary>Dosyaların yayınlandığı URL ön eki.</summary>
        public string RequestPath { get; set; } = "/uploads";

        public long MaxImageBytes { get; set; } = 5 * 1024 * 1024;
        public long MaxDocumentBytes { get; set; } = 10 * 1024 * 1024;
    }
}
