using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectsBuild.Core.Domain;

namespace ProjectsBuild.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
	public void Configure(EntityTypeBuilder<Project> builder)
	{
		builder.ToTable("pb_projects", (table) =>
		{
			table.HasCheckConstraint("chk_projects_name", $"LENGTH(name) > 1 AND LENGTH(name) <= 125");
			table.HasCheckConstraint(
				"chk_projects_status",
				"status IN ('planning', 'building', 'complete')"
			);
		});

		builder.HasKey(p => p.Id);

		// Note: Sqlite does not enforce text/varchar length constraints
		builder.Property(p => p.Id).HasColumnName("id").HasMaxLength(ProjectConstants.IdLength);

		builder
			.Property(p => p.Name)
			.HasColumnName("name")
			.IsRequired()
			.HasMaxLength(ProjectConstants.NameMaxLength);

		builder.Property(p => p.Link).HasColumnName("link").HasMaxLength(256);

		builder.Property(p => p.Description).HasColumnName("description").HasMaxLength(-1);

		builder.Property(p => p.Notes).HasColumnName("notes");

		builder
			.Property(p => p.Status)
			.HasColumnName("status")
			// .HasConversion<string>() // Default string conversion matches enum value (PascalCase by enum convention)
			.HasConversion(
				status => status.ToString().ToLowerInvariant(),
				value => Enum.Parse<ProjectStatus>(value, true)
			)
			.IsRequired()
			.HasMaxLength(10)
			// Note: For exploration, consistent with other implementations
			// - Default value is for raw SQL or table UI work only. All C# logic enforces providing status value
			// - Specify sentinel value to resolve EF Core warning about SQL default matching enum CLR default.
			.HasDefaultValueSql("'planning'")
			.HasSentinel((ProjectStatus)(-1));

		builder.Property(p => p.DateCompleted).HasColumnName("date_completed");

		builder.Property(p => p.Rating).HasColumnName("rating");

		builder.Property(p => p.Recommend).HasColumnName("recommend");
	}
}
