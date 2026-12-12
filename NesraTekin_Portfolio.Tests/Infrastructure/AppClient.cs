using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;

namespace NesraTekin_Portfolio.Tests.Infrastructure
{
    /// <summary>
    /// Tarayıcı gibi davranan küçük HTTP yardımcısı: çerezleri tutar, formdaki CSRF token'ını
    /// okuyup POST isteğine ekler.
    /// </summary>
    public sealed partial class AppClient : IDisposable
    {
        private readonly HttpClient _http;

        public AppClient(HttpClient http) => _http = http;

        public HttpClient Http => _http;

        public async Task<(HttpStatusCode Status, string Body)> GetAsync(string path)
        {
            using var response = await _http.GetAsync(path);
            return (response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        public async Task<string> GetOkAsync(string path)
        {
            var (status, body) = await GetAsync(path);
            Assert.True(status == HttpStatusCode.OK, $"GET {path} → {(int)status}");
            return body;
        }

        public static string ExtractToken(string html)
        {
            var match = TokenRegex().Match(html);
            Assert.True(match.Success, "Sayfada __RequestVerificationToken bulunamadı.");
            return WebUtility.HtmlDecode(match.Groups[1].Value);
        }

        /// <summary>tokenSourcePath sayfasından CSRF token'ı alır ve formu gönderir.</summary>
        public async Task<HttpResponseMessage> PostFormAsync(string path, string tokenSourcePath, IDictionary<string, string> fields,
            IDictionary<string, string> headers = null)
        {
            var token = ExtractToken(await GetOkAsync(tokenSourcePath));
            var data = new Dictionary<string, string>(fields) { ["__RequestVerificationToken"] = token };
            using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = new FormUrlEncodedContent(data) };
            if (headers != null)
            {
                foreach (var (key, value) in headers)
                {
                    request.Headers.TryAddWithoutValidation(key, value);
                }
            }

            return await _http.SendAsync(request);
        }

        public async Task<HttpResponseMessage> PostMultipartAsync(string path, string tokenSourcePath, IDictionary<string, string> fields,
            string fileField, string fileName, byte[] content, string contentType)
        {
            var token = ExtractToken(await GetOkAsync(tokenSourcePath));
            var form = new MultipartFormDataContent { { new StringContent(token), "__RequestVerificationToken" } };
            foreach (var (key, value) in fields)
            {
                form.Add(new StringContent(value), key);
            }

            var file = new ByteArrayContent(content);
            file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            form.Add(file, fileField, fileName);

            return await _http.PostAsync(path, form);
        }

        public async Task LoginAsync(string email, string password)
        {
            using var response = await PostFormAsync("/Admin/Account/Login", "/Admin/Account/Login",
                new Dictionary<string, string> { ["Email"] = email, ["Password"] = password });
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Admin", response.Headers.Location?.OriginalString ?? string.Empty);
        }

        public void Dispose() => _http.Dispose();

        [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
        private static partial Regex TokenRegex();
    }
}
