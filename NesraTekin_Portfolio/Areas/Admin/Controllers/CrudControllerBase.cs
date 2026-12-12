using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Infrastructure;
using System.Linq.Expressions;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>
    /// Liste tipindeki içerikler (deneyim, eğitim, yetenek...) için ortak CRUD akışı.
    /// Formdan yalnızca <see cref="EditableFields"/> içindeki alanlar alınır (overposting koruması);
    /// silme işlemi yalnızca POST + CSRF token ile yapılabilir.
    /// </summary>
    public abstract class CrudControllerBase<T> : AdminControllerBase where T : class, new()
    {
        protected readonly IGenericService<T> Service;
        protected readonly IFileStorageService Storage;

        protected CrudControllerBase(IGenericService<T> service, IFileStorageService storage)
        {
            Service = service;
            Storage = storage;
        }

        /// <summary>Mesajlarda kullanılan ad (ör. "Deneyim").</summary>
        protected abstract string EntityDisplayName { get; }

        /// <summary>Formdan güncellenebilecek alanlar.</summary>
        protected abstract Expression<Func<T, object>>[] EditableFields { get; }

        /// <summary>Varsa görsel alanı.</summary>
        protected virtual ImageField<T> Image => null;

        [HttpGet]
        public virtual IActionResult Index() => View(Service.TGetList());

        [HttpGet]
        public virtual IActionResult Create() => EditView(CreateNew(), isNew: true);

        [HttpPost]
        public virtual async Task<IActionResult> Create(IFormFile imageFile)
        {
            var entity = CreateNew();
            if (!await TryUpdateModelAsync(entity, string.Empty, EditableFields) ||
                !await ImageFieldHandler.ApplyAsync(entity, Image, imageFile, false, Storage, ModelState))
            {
                return EditView(entity, isNew: true);
            }

            Service.TAdd(entity);
            ContentChanged();
            Success($"{EntityDisplayName} eklendi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public virtual IActionResult Edit(int id)
        {
            var entity = Service.TGetByID(id);
            return entity == null ? NotFound() : EditView(entity, isNew: false);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Edit(int id, IFormFile imageFile, bool removeImage = false)
        {
            var entity = Service.TGetByID(id);
            if (entity == null)
            {
                return NotFound();
            }

            var previousImage = Image?.Get(entity);
            if (!await TryUpdateModelAsync(entity, string.Empty, EditableFields) ||
                !await ImageFieldHandler.ApplyAsync(entity, Image, imageFile, removeImage, Storage, ModelState))
            {
                return EditView(entity, isNew: false);
            }

            Service.TUpdate(entity);
            if (Image != null)
            {
                ImageFieldHandler.CleanupReplaced(previousImage, Image.Get(entity), Storage);
            }

            ContentChanged();
            Success($"{EntityDisplayName} güncellendi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public virtual IActionResult Delete(int id)
        {
            var entity = Service.TGetByID(id);
            if (entity == null)
            {
                return NotFound();
            }

            var image = Image?.Get(entity);
            Service.TDelete(entity);
            Storage.Delete(image);

            ContentChanged();
            Success($"{EntityDisplayName} silindi.");
            return RedirectToAction(nameof(Index));
        }

        protected virtual T CreateNew() => new();

        protected IActionResult EditView(T entity, bool isNew)
        {
            ViewData["IsNew"] = isNew;
            return View("Edit", entity);
        }
    }
}
