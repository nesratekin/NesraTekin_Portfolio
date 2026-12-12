using Microsoft.Extensions.Options;

namespace NesraTekin_Portfolio.Infrastructure
{
    public record FileSaveResult(bool Success, string Url, string Error)
    {
        public static FileSaveResult Ok(string url) => new(true, url, null);
        public static FileSaveResult Fail(string error) => new(false, null, error);
    }

    public interface IFileStorageService
    {
        Task<FileSaveResult> SaveImageAsync(IFormFile file, string folder, CancellationToken ct = default);
        Task<FileSaveResult> SaveDocumentAsync(IFormFile file, string folder, CancellationToken ct = default);

        /// <summary>Yalnızca bu servis tarafından yüklenmiş (/uploads/...) dosyaları siler.</summary>
        void Delete(string url);

        /// <summary>/uploads/... adresinin fiziksel yolunu verir; geçersizse null.</summary>
        string GetPhysicalPath(string url);

        string RootPath { get; }
    }

    /// <summary>
    /// Güvenli dosya yükleme: uzantı beyaz listesi + dosya imzası (magic bytes) kontrolü,
    /// boyut sınırı, rastgele dosya adı ve dizin dışına çıkma (path traversal) koruması.
    /// SVG yüklenmesine izin verilmez (içinde script barındırabilir).
    /// </summary>
    public class FileStorageService : IFileStorageService
    {
        private static readonly HashSet<string> AllowedFolders = new(StringComparer.OrdinalIgnoreCase)
        {
            "profile", "hero", "portfolio", "services", "experience", "certificates", "testimonials", "seo", "cv"
        };

        private static readonly Dictionary<string, byte[][]> ImageSignatures = new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
            [".jpeg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
            [".png"] = new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } },
            [".gif"] = new[] { "GIF87a"u8.ToArray(), "GIF89a"u8.ToArray() },
            [".webp"] = new[] { "RIFF"u8.ToArray() }
        };

        private static readonly byte[] PdfSignature = "%PDF-"u8.ToArray();

        private readonly FileStorageOptions _options;
        private readonly ILogger<FileStorageService> _logger;

        public FileStorageService(IOptions<FileStorageOptions> options, IWebHostEnvironment env, ILogger<FileStorageService> logger)
        {
            _options = options.Value;
            _logger = logger;
            RootPath = Path.GetFullPath(Path.IsPathRooted(_options.RootPath)
                ? _options.RootPath
                : Path.Combine(env.ContentRootPath, _options.RootPath));
            Directory.CreateDirectory(RootPath);
        }

        public string RootPath { get; }

        public Task<FileSaveResult> SaveImageAsync(IFormFile file, string folder, CancellationToken ct = default)
        {
            var extension = Path.GetExtension(file?.FileName ?? string.Empty).ToLowerInvariant();
            if (!ImageSignatures.TryGetValue(extension, out var signatures))
            {
                return Task.FromResult(FileSaveResult.Fail("Yalnızca JPG, PNG, WEBP veya GIF görseller yüklenebilir."));
            }

            return SaveAsync(file, folder, extension, _options.MaxImageBytes, header =>
                signatures.Any(sig => header.AsSpan().StartsWith(sig)) &&
                (extension != ".webp" || (header.Length >= 12 && header.AsSpan(8, 4).SequenceEqual("WEBP"u8))), ct);
        }

        public Task<FileSaveResult> SaveDocumentAsync(IFormFile file, string folder, CancellationToken ct = default)
        {
            var extension = Path.GetExtension(file?.FileName ?? string.Empty).ToLowerInvariant();
            if (extension != ".pdf")
            {
                return Task.FromResult(FileSaveResult.Fail("CV yalnızca PDF formatında yüklenebilir."));
            }

            return SaveAsync(file, folder, extension, _options.MaxDocumentBytes, header => header.AsSpan().StartsWith(PdfSignature), ct);
        }

        private async Task<FileSaveResult> SaveAsync(IFormFile file, string folder, string extension, long maxBytes,
            Func<byte[], bool> signatureCheck, CancellationToken ct)
        {
            if (file == null || file.Length == 0)
            {
                return FileSaveResult.Fail("Dosya seçilmedi veya dosya boş.");
            }

            if (file.Length > maxBytes)
            {
                return FileSaveResult.Fail($"Dosya boyutu en fazla {maxBytes / (1024 * 1024)} MB olabilir.");
            }

            if (!AllowedFolders.Contains(folder))
            {
                throw new ArgumentException($"Geçersiz yükleme klasörü: {folder}", nameof(folder));
            }

            var header = new byte[16];
            await using (var stream = file.OpenReadStream())
            {
                var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
                Array.Resize(ref header, read);
            }

            if (!signatureCheck(header))
            {
                return FileSaveResult.Fail("Dosya içeriği uzantısıyla uyuşmuyor. Lütfen geçerli bir dosya yükleyin.");
            }

            var directory = Path.Combine(RootPath, folder.ToLowerInvariant());
            Directory.CreateDirectory(directory);

            var fileName = $"{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(directory, fileName);

            await using (var target = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await file.CopyToAsync(target, ct);
            }

            _logger.LogInformation("Dosya yüklendi: {Folder}/{FileName} ({Length} bayt)", folder, fileName, file.Length);
            return FileSaveResult.Ok($"{_options.RequestPath.TrimEnd('/')}/{folder.ToLowerInvariant()}/{fileName}");
        }

        public void Delete(string url)
        {
            var path = GetPhysicalPath(url);
            if (path == null || !File.Exists(path))
            {
                return;
            }

            try
            {
                File.Delete(path);
            }
            catch (IOException ex)
            {
                _logger.LogWarning(ex, "Dosya silinemedi: {Path}", path);
            }
        }

        public string GetPhysicalPath(string url)
        {
            var prefix = _options.RequestPath.TrimEnd('/') + "/";
            if (string.IsNullOrWhiteSpace(url) || !url.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var relative = url[prefix.Length..].Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.GetFullPath(Path.Combine(RootPath, relative));

            // Path traversal koruması: sonuç kök klasörün içinde olmalı.
            return fullPath.StartsWith(RootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                ? fullPath
                : null;
        }
    }
}
