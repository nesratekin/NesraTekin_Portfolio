using System.Text;

namespace NesraTekin_Portfolio.Tests.Infrastructure
{
    /// <summary>Yükleme testleri için geçerli / geçersiz örnek dosyalar.</summary>
    public static class TestFiles
    {
        /// <summary>1x1 piksel geçerli PNG.</summary>
        public static readonly byte[] Png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

        /// <summary>Uzantısı .png olan ama içeriği HTML/script olan sahte dosya.</summary>
        public static readonly byte[] FakePng = Encoding.UTF8.GetBytes("<html><script>alert(1)</script></html>");

        public static readonly byte[] Pdf = Encoding.ASCII.GetBytes(
            "%PDF-1.4\n1 0 obj << /Type /Catalog >> endobj\ntrailer << /Root 1 0 R >>\n%%EOF\n");

        public static readonly byte[] Svg = Encoding.UTF8.GetBytes(
            "<svg xmlns=\"http://www.w3.org/2000/svg\"><script>alert(1)</script></svg>");
    }
}
