namespace NesraTekin_Portfolio.Infrastructure
{
    /// <summary>
    /// Veritabanında UTC tutulan tarihleri Türkiye saatiyle gösterir.
    /// (Hosting sunucusunun saat dilimi genellikle UTC olduğundan ToLocalTime() kullanılmaz.)
    /// </summary>
    public static class TimeDisplay
    {
        private static readonly TimeZoneInfo Turkey = ResolveTurkey();

        public static string Format(DateTime? utc, string format = "dd.MM.yyyy HH:mm")
        {
            if (!utc.HasValue)
            {
                return string.Empty;
            }

            var value = DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc);
            return TimeZoneInfo.ConvertTimeFromUtc(value, Turkey).ToString(format);
        }

        private static TimeZoneInfo ResolveTurkey()
        {
            foreach (var id in new[] { "Europe/Istanbul", "Turkey Standard Time" })
            {
                if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone))
                {
                    return zone;
                }
            }

            return TimeZoneInfo.CreateCustomTimeZone("TRT", TimeSpan.FromHours(3), "Türkiye", "Türkiye");
        }
    }
}
