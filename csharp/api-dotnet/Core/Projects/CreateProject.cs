using ProjectsBuild.Core.Domain;
using ProjectsBuild.Core.Persistence;

namespace ProjectsBuild.Core.Projects;

// Note: positional parameters are inherited through redeclaring and explicitly passing to base constructor
internal sealed record CreateProjectRequestP(
	string Name,
	string? Link,
	string? Description,
	string? Notes,
	ProjectStatus Status,
	DateOnly? DateCompleted,
	int? Rating,
	bool? Recommend
) : ProjectInputBaseP(Name, Link, Description, Notes, Status, DateCompleted, Rating, Recommend);

// Note: initialization parameters are inherited implicitly
public sealed record CreateProjectRequest : ProjectInputBase;

// ? public union CreateProjectRequestU(Planning, Building, Complete);

public sealed record CreateProjectResponse : ProjectEntityBase;

public static class CreateProject
{
	public static async Task<CreateProjectResponse> Handle(
		CreateProjectRequest request,
		IProjectBuildDbContext dbContext,
		CancellationToken cancellationToken
	)
	{
		var project = new Project
		{
			Id = Guid.NewGuid().ToString("N")[..ProjectConstants.IdLength],
			Name = request.Name,
			Status = request.Status,
			Link = request.Link,
			Description = request.Description,
			Notes = request.Notes,
			DateCompleted = request.DateCompleted,
			Rating = request.Rating,
			Recommend = request.Recommend,
		};
		// var project = ProjectDomain.Create();

		var _t1 = await dbContext.Projects.AddAsync(project, cancellationToken);
		var _t2 = await dbContext.SaveChangesAsync(cancellationToken);

		return new CreateProjectResponse
		{
			Id = project.Id,
			Name = project.Name,
			Status = project.Status,
			Link = project.Link,
			Description = project.Description,
			Notes = project.Notes,
			DateCompleted = request.DateCompleted,
			Rating = request.Rating,
			Recommend = request.Recommend,
		};
	}
}
