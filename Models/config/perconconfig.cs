using gym.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gym.Models.config
{
    public class perconconfig<T> : IEntityTypeConfiguration<T> where T : person

    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("Varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("Varchar")
                .HasMaxLength(100);
            builder.ComplexProperty(x => x.Address);
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("valid email", "Email LIKE '_%@%.com'");
                x.HasCheckConstraint("valid phone", "LEN(Phone) = 11 AND (    Phone LIKE '010%'   OR Phone LIKE '011%'   OR Phone LIKE '012%'   OR Phone LIKE '015%') ");

            }

            );




        }
    }
}
