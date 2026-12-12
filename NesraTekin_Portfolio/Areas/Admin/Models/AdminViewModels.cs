using EntityLayer.Concrete;
using System.ComponentModel.DataAnnotations;

namespace NesraTekin_Portfolio.Areas.Admin.Models
{
    public class LoginViewModel
    {
        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Beni hatırla")]
        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Display(Name = "Mevcut şifre")]
        [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Display(Name = "Yeni şifre")]
        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        [StringLength(128, MinimumLength = 10, ErrorMessage = "Şifre en az {2} karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "Yeni şifre (tekrar)")]
        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifreler eşleşmiyor.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }

    public class ProfileViewModel
    {
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Display(Name = "E-posta (giriş adı)")]
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(150)]
        public string Email { get; set; }

        [Display(Name = "Mevcut şifre (onay için)")]
        [Required(ErrorMessage = "Değişiklikleri onaylamak için mevcut şifrenizi girin.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        public DateTime? LastLoginAt { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalMessages { get; init; }
        public int UnreadMessages { get; init; }
        public int ProjectCount { get; init; }
        public int SkillCount { get; init; }
        public int ExperienceCount { get; init; }
        public int EducationCount { get; init; }
        public int CertificateCount { get; init; }
        public bool HasCv { get; init; }
        public bool SiteUrlConfigured { get; init; }
        public IReadOnlyList<Message> LatestMessages { get; init; }
    }
}
