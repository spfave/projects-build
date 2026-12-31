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
		// Find:
		// - PK based lookup, guarantees uniqueness or not found
		// - checks change tracker first, otherwise DB query
		// - returns nullable entity, does not support `Select` projection
		// - favor when retrieving domain entities for subsequent modification (inline or with domain model behavior)
		// var projectFd = await dbContext.Projects.FindAsync([request.Id], cancellationToken);

		// First:
		// - DB query, supports `Select` projection
		// - no uniqueness enforcement
		// - requires `OrderBy` for deterministic result if multiple matches
		// - favor when query intentionally allows multiple matches and need one result
		// var projectFr = await dbContext.Projects.FirstOrDefaultAsync(
		// 	p => p.Id == request.Id,
		// 	cancellationToken
		// );

		// Single/Where + Single:
		// - DB query, supports `Select` projection
		// - throws if multiple matches
		// - favor when query is for unique non-primary-key lookups, or for entity `Select` projection
		var project = await dbContext
			.Projects.Where(p => p.Id == request.Id)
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
			.SingleOrDefaultAsync(cancellationToken); // with previous `Where`
		// .SingleOrDefaultAsync(p => p.Id == request.Id, cancellationToken); // predicate overload

		return project;
	}
}
