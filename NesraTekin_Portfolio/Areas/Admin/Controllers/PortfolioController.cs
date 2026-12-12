using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using NesraTekin_Portfolio.Infrastructure;
using System.Linq.Expressions;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>Projeler ve proje görselleri. /Admin/Portfolio</summary>
    public class PortfolioController : CrudControllerBase<Portfolio>
    {
        private readonly IPortfolioService _portfolioService;
        private readonly IPortfolioImageService _imageService;

        public PortfolioController(IPortfolioService service, IPortfolioImageService imageService, IFileStorageService storage)
            : base(service, storage)
        {
            _portfolioService = service;
            _imageService = imageService;
        }

        protected override string EntityDisplayName => "Proje";

        protected override Expression<Func<Portfolio, object>>[] EditableFields => new Expression<Func<Portfolio, object>>[]
        {
            x => x.PortfolioName, x => x.PortfolioPlatform, x => x.PortfolioDescription, x => x.PortfolioImageUrl,
            x => x.PortfolioProjectUrl, x => x.PortfolioSourceUrl, x => x.PortfolioStatus, x => x.DisplayOrder
        };

        protected override ImageField<Portfolio> Image =>
            new(nameof(Portfolio.PortfolioImageUrl), "portfolio", x => x.PortfolioImageUrl, (x, v) => x.PortfolioImageUrl = v);

        protected override Portfolio CreateNew() => new() { PortfolioStatus = true };

        [HttpGet]
        public override IActionResult Edit(int id)
        {
            var entity = Service.TGetByID(id);
            if (entity == null)
            {
                return NotFound();
            }

            ViewData["Images"] = _imageService.TGetListbyFilter(x => x.PortfolioID == id);
            return EditView(entity, isNew: false);
        }

        [HttpPost]
        public override async Task<IActionResult> Edit(int id, IFormFile imageFile, bool removeImage = false)
        {
            ViewData["Images"] = _imageService.TGetListbyFilter(x => x.PortfolioID == id);
            return await base.Edit(id, imageFile, removeImage);
        }

        /// <summary>Proje silinince ek görsellerin dosyaları da silinir (veritabanında cascade delete).</summary>
        [HttpPost]
        public override IActionResult Delete(int id)
        {
            var imageUrls = _imageService.TGetListbyFilter(x => x.PortfolioID == id).Select(x => x.ImageUrl).ToList();
            var result = base.Delete(id);
            if (result is RedirectToActionResult)
            {
                imageUrls.ForEach(Storage.Delete);
            }

            return result;
        }

        [HttpPost]
        public async Task<IActionResult> AddImage(int id, IFormFile file, string caption, int displayOrder = 0)
        {
            var portfolio = _portfolioService.TGetByID(id);
            if (portfolio == null)
            {
                return NotFound();
            }

            var saved = await Storage.SaveImageAsync(file, "portfolio");
            if (!saved.Success)
            {
                Error(saved.Error);
                return RedirectToAction(nameof(Edit), new { id });
            }

            _imageService.TAdd(new PortfolioImage
            {
                PortfolioID = id,
                ImageUrl = saved.Url,
                Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim()[..Math.Min(caption.Trim().Length, 250)],
                DisplayOrder = Math.Clamp(displayOrder, 0, 9999)
            });

            ContentChanged();
            Success("Görsel eklendi.");
            return RedirectToAction(nameof(Edit), new { id });
        }

        [HttpPost]
        public IActionResult DeleteImage(int imageId)
        {
            var image = _imageService.TGetByID(imageId);
            if (image == null)
            {
                return NotFound();
            }

            var portfolioId = image.PortfolioID;
            _imageService.TDelete(image);
            Storage.Delete(image.ImageUrl);

            ContentChanged();
            Success("Görsel silindi.");
            return RedirectToAction(nameof(Edit), new { id = portfolioId });
        }
    }
}
