using Microsoft.AspNetCore.Mvc.ModelBinding;
using NesraTekin_Portfolio.Infrastructure;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>Bir varlığın görsel alanını tanımlar (hangi property, hangi klasör).</summary>
    public sealed class ImageField<T>
    {
        public ImageField(string propertyName, string folder, Func<T, string> get, Action<T, string> set)
        {
            PropertyName = propertyName;
            Folder = folder;
            Get = get;
            Set = set;
        }

        public string PropertyName { get; }
        public string Folder { get; }
        public Func<T, string> Get { get; }
        public Action<T, string> Set { get; }
    }

    /// <summary>Görsel yükleme / adres doğrulama / kaldırma işlemlerinin ortak mantığı.</summary>
    public static class ImageFieldHandler
    {
        /// <param name="previousValue">Kayıttaki eski değer (yeni kayıtta null).</param>
        /// <returns>İşlem başarılıysa true; hata varsa ModelState'e eklenir.</returns>
        public static async Task<bool> ApplyAsync<T>(T entity, ImageField<T> field, IFormFile upload, bool remove,
            IFileStorageService storage, ModelStateDictionary modelState)
        {
            if (field == null)
            {
                return true;
            }

            if (remove)
            {
                field.Set(entity, null);
            }

            if (upload != null && upload.Length > 0)
            {
                var result = await storage.SaveImageAsync(upload, field.Folder);
                if (!result.Success)
                {
                    modelState.AddModelError(field.PropertyName, result.Error);
                    return false;
                }

                field.Set(entity, result.Url);
            }

            if (!UrlExtensions.IsSafeImageUrl(field.Get(entity)))
            {
                modelState.AddModelError(field.PropertyName, "Görsel adresi '/' ile başlayan site içi bir yol veya https:// ile başlayan bir adres olmalıdır.");
                return false;
            }

            return true;
        }

        /// <summary>Kayıt başarıyla güncellendikten sonra artık kullanılmayan eski yüklemeyi siler.</summary>
        public static void CleanupReplaced(string previousValue, string currentValue, IFileStorageService storage)
        {
            if (!string.IsNullOrEmpty(previousValue) && !string.Equals(previousValue, currentValue, StringComparison.Ordinal))
            {
                storage.Delete(previousValue);
            }
        }
    }
}
