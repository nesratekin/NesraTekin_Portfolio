using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    // Uzunluk sınırları entity üzerindeki [StringLength] niteliklerinden otomatik alınır.
    // Burada yalnızca ilişkiler, indexler ve varsayılan değerler tanımlanır.

    internal class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
    {
        public void Configure(EntityTypeBuilder<Experience> b) => b.HasIndex(x => x.DisplayOrder);
    }

    internal class EducationConfiguration : IEntityTypeConfiguration<Education>
    {
        public void Configure(EntityTypeBuilder<Education> b) => b.HasIndex(x => x.DisplayOrder);
    }

    internal class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
    {
        public void Configure(EntityTypeBuilder<Certificate> b) => b.HasIndex(x => x.DisplayOrder);
    }

    internal class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> b) => b.HasIndex(x => x.DisplayOrder);
    }

    internal class SkillConfiguration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> b)
        {
            b.HasIndex(x => new { x.SkillCategory, x.DisplayOrder });
            b.ToTable(t => t.HasCheckConstraint("CK_Skills_SkillValue", "[SkillValue] BETWEEN 0 AND 100"));
        }
    }

    internal class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
    {
        public void Configure(EntityTypeBuilder<Testimonial> b) => b.HasIndex(x => x.DisplayOrder);
    }

    internal class SocialMediaConfiguration : IEntityTypeConfiguration<SocialMedia>
    {
        public void Configure(EntityTypeBuilder<SocialMedia> b)
        {
            b.Property(x => x.SocialMediaIcon).HasMaxLength(60);
            b.HasIndex(x => new { x.SocialMediaStatus, x.DisplayOrder });
        }
    }

    internal class PortfolioConfiguration : IEntityTypeConfiguration<Portfolio>
    {
        public void Configure(EntityTypeBuilder<Portfolio> b)
        {
            b.HasIndex(x => new { x.PortfolioStatus, x.DisplayOrder });

            b.HasMany(x => x.Images)
             .WithOne(x => x.Portfolio)
             .HasForeignKey(x => x.PortfolioID)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }

    internal class PortfolioImageConfiguration : IEntityTypeConfiguration<PortfolioImage>
    {
        public void Configure(EntityTypeBuilder<PortfolioImage> b) => b.HasIndex(x => new { x.PortfolioID, x.DisplayOrder });
    }

    internal class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> b)
        {
            b.Property(x => x.Date).HasDefaultValueSql("SYSUTCDATETIME()");
            b.HasIndex(x => new { x.IsRead, x.Date });
            b.HasIndex(x => x.Date);
        }
    }

    internal class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> b) => b.Property(x => x.FullName).HasMaxLength(100);
    }
}
