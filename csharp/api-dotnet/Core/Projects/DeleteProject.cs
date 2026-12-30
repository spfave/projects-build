using Microsoft.EntityFrameworkCore;
using ProjectsBuild.Core.Persistence;

namespace ProjectsBuild.Core.Projects;

public sealed record DeleteProjectRequest
{
	public required string Id { get; init; }
}

// public sealed record DeleteProjectResponse { };

public static class DeleteProject
{
	public static async Task<bool> Handle(
		DeleteProjectRequest request,
		IProjectBuildDbContext dbContext,
		CancellationToken cancellationToken
	)
	{
		// OPTION: Select/Find then Delete
		// - 2 DB operations
		// - loads entity if needed
		// // var project = await dbContext.Projects.FindAsync([request.Id], cancellationToken);
		// var project = await dbContext
		// 	.Projects.Where(p => p.Id == request.Id)
		// 	.SingleOrDefaultAsync(cancellationToken);
		// // Alternative: create `Project` stub, `new Project { Id = request.Id, }, requires providing all required properties
		// // - EF core can throw if not found

		// if (project is null)
		// 	return false;

		// var t1 = dbContext.Projects.Remove(project);
		// await dbContext.SaveChangesAsync(cancellationToken);
		// return true;

		// OPTION: direct Delete
		// - single DB operation
		// - bypasses change tracker, interceptors, client-side cascade rules (relies on DB cascade/constraints)
		var rowsDeleted = await dbContext
			.Projects.Where(p => p.Id == request.Id)
			.ExecuteDeleteAsync(cancellationToken);
		return rowsDeleted == 1;
	}
}
