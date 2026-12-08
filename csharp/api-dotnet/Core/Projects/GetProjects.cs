using Microsoft.EntityFrameworkCore;
using ProjectsBuild.Core.Persistence;

namespace ProjectsBuild.Core.Projects;

// public sealed record GetProjectsRequest();

public sealed record GetProjectsResponse(string Id, string Name);

// public sealed record GetProjectsResponse
// {
// 	public required string Id { get; init; }
// 	public required string Name { get; init; }
// };

public static class GetProjects
{
	public static async Task<IReadOnlyList<GetProjectsResponse>> Handle(
		IProjectBuildDbContext dbContext,
		CancellationToken cancellationToken
	)
	{
		var projects = await dbContext
			.Projects.AsNoTracking()
			.Select(p => new GetProjectsResponse(p.Id, p.Name))
			// .Select(p => new GetProjectsResponse { Id = p.Id, Name = p.Name })
			.ToListAsync(cancellationToken);

		return projects;
	}
}
