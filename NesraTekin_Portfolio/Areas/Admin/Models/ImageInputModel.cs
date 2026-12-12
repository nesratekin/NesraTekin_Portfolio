namespace NesraTekin_Portfolio.Areas.Admin.Models
{
    /// <summary>_ImageInput partial'ı için parametreler.</summary>
    public class ImageInputModel
    {
        /// <summary>Entity'deki görsel adresi property adı (ör. AboutImageUrl).</summary>
        public string PropertyName { get; init; }
        public string CurrentUrl { get; init; }
        public string Label { get; init; } = "Görsel";
        public string FileInputName { get; init; } = "imageFile";
        public string RemoveInputName { get; init; } = "removeImage";
        public string Hint { get; init; }
    }
}
