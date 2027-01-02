using ProjectsBuild.Core.Persistence;

namespace ProjectsBuild.Core.Projects;

public sealed record UpdateProjectRequest : ProjectInputBase
{
	public required string Id { get; init; }
};

public sealed record UpdateProjectResponse : ProjectEntityBase;

public static class UpdateProject
{
	public static async Task<bool> Handle(
		UpdateProjectRequest request,
		IProjectBuildDbContext dbContext,
		CancellationToken cancellationToken
	)
	{
		// OPTION: Find/Single then Update
		// - 2 DB operations
		var project = await dbContext.Projects.FindAsync([request.Id], cancellationToken);
		// var projectS = await dbContext.Projects.SingleOrDefaultAsync(
		// 	p => p.Id == request.Id,
		// 	cancellationToken
		// );
		if (project is null)
			return false;

		project.Name = request.Name;
		project.Status = request.Status;
		project.Link = request.Link;
		project.Description = request.Description;
		project.Notes = request.Notes;
		project.DateCompleted = request.DateCompleted;
		project.Rating = request.Rating;
		project.Recommend = request.Recommend;
		// var project = ProjectDomain.Update();

		var _t1 = await dbContext.SaveChangesAsync(cancellationToken);
		return true;

		// OPTION: direct Update
		// - single DB operation
		// - bypasses change tracker, interceptors, client-side cascade rules (relies on DB cascade/constraints),
		//   domain model behavior (invariant checks, etc.)
		// var rowsUpdated = await dbContext
		// 	.Projects.Where(p => p.Id == request.Id)
		// 	.ExecuteUpdateAsync(
		// 		p =>
		// 			p.SetProperty(p => p.Name, request.Name)
		// 				.SetProperty(p => p.Link, request.Link)
		// 				.SetProperty(p => p.Description, request.Description)
		// 				.SetProperty(p => p.Notes, request.Notes)
		// 				.SetProperty(p => p.Status, request.Status)
		// 				.SetProperty(p => p.DateCompleted, request.DateCompleted)
		// 				.SetProperty(p => p.Rating, request.Rating)
		// 				.SetProperty(p => p.Recommend, request.Recommend),
		// 		cancellationToken
		// 	);
		// return rowsUpdated == 1;
	}
}
