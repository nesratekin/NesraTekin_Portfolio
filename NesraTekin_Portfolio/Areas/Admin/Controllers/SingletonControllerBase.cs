using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Infrastructure;
using System.Linq.Expressions;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>
    /// Tek kayıttan oluşan içerikler (Hakkımda, Karşılama alanı, İletişim bilgileri) için
    /// "düzenle ve kaydet" akışı. Kayıt yoksa ilk kaydetmede oluşturulur.
    /// </summary>
    public abstract class SingletonControllerBase<T> : AdminControllerBase where T : class, new()
    {
        protected readonly IGenericService<T> Service;
        protected readonly IFileStorageService Storage;

        protected SingletonControllerBase(IGenericService<T> service, IFileStorageService storage)
        {
            Service = service;
            Storage = storage;
        }

        protected abstract string EntityDisplayName { get; }
        protected abstract Expression<Func<T, object>>[] EditableFields { get; }
        protected abstract int GetId(T entity);
        protected virtual ImageField<T> Image => null;

        [HttpGet]
        public IActionResult Index() => View("Edit", LoadForEdit());

        [HttpPost]
        [ActionName("Index")]
        public async Task<IActionResult> Save(IFormFile imageFile, bool removeImage = false)
        {
            var entity = LoadForEdit();
            var isNew = GetId(entity) == 0;
            var previousImage = Image?.Get(entity);

            if (!await TryUpdateModelAsync(entity, string.Empty, EditableFields) ||
                !await ImageFieldHandler.ApplyAsync(entity, Image, imageFile, removeImage, Storage, ModelState))
            {
                return View("Edit", entity);
            }

            if (isNew)
            {
                Service.TAdd(entity);
            }
            else
            {
                Service.TUpdate(entity);
            }

            if (Image != null)
            {
                ImageFieldHandler.CleanupReplaced(previousImage, Image.Get(entity), Storage);
            }

            ContentChanged();
            Success($"{EntityDisplayName} kaydedildi.");
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Mevcut kaydı değişiklik takibi açık şekilde yükler; yoksa yeni nesne döner.</summary>
        private T LoadForEdit()
        {
            var first = Service.TGetFirst();
            return first == null ? new T() : Service.TGetByID(GetId(first)) ?? new T();
        }
    }
}
