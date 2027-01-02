using ProjectsBuild.Core.Domain;

namespace ProjectsBuild.Core.Projects;

// ----------------------------------------------------------------------------------- //
// SINGLE TYPE APPROACH

// Note: initialization syntax, parameters are implicitly inherited
public closed record ProjectBase
{
	public virtual required string Name { get; init; }
	public virtual string? Link { get; init; }
	public virtual string? Description { get; init; }
	public virtual string? Notes { get; init; }
	public required ProjectStatus Status { get; init; }
	public DateOnly? DateCompleted { get; init; }
	public int? Rating { get; init; }
	public bool? Recommend { get; init; }
}

public record ProjectEntityBase : ProjectBase
{
	public required string Id { get; init; }
}

public closed record ProjectInputBase : ProjectBase
{
	public override required string Name
	{
		get;
		init => field = value.Trim();
	}
	public override string? Link
	{
		get;
		init => field = value?.Trim();
	}
	public override string? Description
	{
		get;
		init => field = value?.Trim();
	}
	public override string? Notes
	{
		get;
		init => field = value?.Trim();
	}
}

// internal static class ProjectMapping
// {
// 	public static ProjectEntityBase ToResponse(this Project project) =>
// 		new()
// 		{
// 			Id = project.Id,
// 			Name = project.Name,
// 			Link = project.Link,
// 			Description = project.Description,
// 			Notes = project.Notes,
// 			Status = project.Status,
// 			DateCompleted = project.DateCompleted,
// 			Rating = project.Rating,
// 			Recommend = project.Recommend,
// 		};
// }

// Note: primary constructor syntax, requires positional parameters be redeclared and passed explicitly
// to base constructor when inheriting
internal closed record ProjectInputBaseP(
	string Name,
	string? Link,
	string? Description,
	string? Notes,
	ProjectStatus Status,
	DateOnly? DateCompleted,
	int? Rating,
	bool? Recommend
)
{
	public required string Name { get; init; } = Name.Trim();
	public string? Link { get; init; } = Link?.Trim();
	public string? Description { get; init; } = Description?.Trim();
	public string? Notes { get; init; } = Notes?.Trim();
}

// ----------------------------------------------------------------------------------- //
// UNION TYPE APPROACH

// public closed record ProjectSharedBase
// {
// 	public required string Name
// 	{
// 		get;
// 		init => field = value.Trim();
// 	}
// 	public string? Link
// 	{
// 		get;
// 		init => field = value?.Trim();
// 	}
// 	public string? Description
// 	{
// 		get;
// 		init => field = value?.Trim();
// 	}
// 	public string? Notes
// 	{
// 		get;
// 		init => field = value?.Trim();
// 	}
// 	public required ProjectStatus Status { get; init; }
// }
