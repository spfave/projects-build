using Microsoft.EntityFrameworkCore;
using ProjectsBuild.Core.Domain;
using ProjectsBuild.Core.Persistence;

namespace ProjectsBuild.Core.Projects;

public sealed record GetProjectRequest
{
	public required string Id { get; init; }
}

public sealed record GetProjectResponse
{
	public required string Id { get; init; }
	public required string Name { get; init; }
	public string? Link { get; init; }
	public string? Description { get; init; }
	public string? Notes { get; init; }
	public required ProjectStatus Status { get; init; }
	public DateOnly? DateCompleted { get; init; }
	public int? Rating { get; init; }
	public bool? Recommend { get; init; }
};

public static class GetProjectById
{
	public static async Task<GetProjectResponse?> Handle(
		GetProjectRequest request,
		IProjectBuildDbContext dbContext,
		CancellationToken cancellationToken
	)
	{
		var project = await dbContext
			.Projects.AsNoTracking()
			.Where(p => p.Id == request.Id)
			.Select(p => new GetProjectResponse
			{
				Id = p.Id,
				Name = p.Name,
				Link = p.Link,
				Description = p.Description,
				Notes = p.Notes,
				Status = p.Status,
				DateCompleted = p.DateCompleted,
				Rating = p.Rating,
				Recommend = p.Recommend,
			})
			.SingleOrDefaultAsync(cancellationToken);

		return project;
	}
}
