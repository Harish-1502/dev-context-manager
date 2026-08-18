using DevContextManager.Domain.Projects;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevContextManager.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration
    : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(project => project.Id);

        builder
            .Property(project => project.Id)
            .ValueGeneratedNever();

        builder
            .Property(project => project.Name)
            .IsRequired();

        builder
            .Property(project => project.RootPath)
            .IsRequired()
            .UseCollation("NOCASE");

        builder
            .Property(project => project.CreatedAtUtc)
            .IsRequired();

        builder
            .Property(project => project.UpdatedAtUtc)
            .IsRequired();

        builder
            .HasIndex(project => project.RootPath)
            .IsUnique();
    }
}
