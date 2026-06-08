using E_Learning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Learning.Infrastructure.Persistence.Configurations;

public class LearnerConfiguration : IEntityTypeConfiguration<Learner>
{
    public void Configure(EntityTypeBuilder<Learner> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(l => l.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(l => l.NationalId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(l => l.Department)
            .HasMaxLength(100);

        builder.HasIndex(l => l.NationalId).IsUnique();
        builder.HasIndex(l => l.Email);
    }
}
