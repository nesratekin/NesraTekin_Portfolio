using Microsoft.AspNetCore.Identity;

namespace EntityLayer.Concrete
{
    /// <summary>Admin paneli kullanıcısı (ASP.NET Core Identity).</summary>
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}
