using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clipit.Data.Config;

public class UrlConfig: IEntityTypeConfiguration<Url>
{
        public void Configure(EntityTypeBuilder<Url> builder)
        {
            builder.HasKey((e) => e.Id);
            builder.HasIndex((e) => e.ShortCode).IsUnique();
            builder.Property((e) => e.ShortCode).IsRequired().HasMaxLength(6);
            builder.Property((e) => e.FullUrl).IsRequired().HasMaxLength(2048);
        }
}
