// global using ProjectId = string; // Note: Works but overrides to much

namespace ProjectsBuild.Core.Domain;

public static class ProjectConstants
{
	public const int IdLength = 8;
	public const int NameMinLength = 2;
	public const int NameMaxLength = 125;
	public static readonly IReadOnlyList<string> Statuses = ["planning", "building", "complete"];

	private static readonly Dictionary<string, string> StatusDict = Statuses.ToDictionary(
		ps => ps.ToUpperInvariant(),
		ps => ps
	);

	private static void Explore()
	{
		var bc = Statuses.Contains("");
		var bd = StatusDict.TryGetValue("PLANNING", out var psD_); // no intellisense on keys
		var psD = StatusDict["PLANNING"]; // no intellisense on keys
		var psE = ProjectStatus.Building.ToString();
		// var psC = ProjectStatusT.Building;
	}
}

public readonly record struct ProjectId(string Id);

// Note: Type applied definition for enum int to JSON string serialization/deserialization. Cannot specify namingPolicy with attribute (e.g. camel case)
// [JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProjectStatus
{
	// [JsonStringEnumMemberName("planning")] // Note: Define custom string value for serialization/deserialization. Works with global applied or type applied serialization/deserialization. Flows through to OpenAPI docs
	Planning,

	Building,

	Complete,
}

// ----------------------------------------------------------------------------------- //
// Project "ANEMIC" data model

public sealed class Project
{
	// public required ProjectId Id { get; init; }
	public required string Id { get; init; }
	public required string Name { get; set; }
	public string? Link { get; set; }
	public string? Description { get; set; }
	public string? Notes { get; set; }
	public required ProjectStatus Status { get; set; }
	public DateOnly? DateCompleted { get; set; }
	public int? Rating { get; set; }
	public bool? Recommend { get; set; }
}

// ----------------------------------------------------------------------------------- //
// Project DOMAIN model

// public sealed class ProjectDomain
// {
// 	public required ProjectId Id { get; init; }
// 	public required string Name { get; private set; }
// 	public string? Link { get; private set; }
// 	public string? Description { get; private set; }
// 	public string? Notes { get; private set; }
// 	public ProjectStatus Status { get; private set; }
// 	public DateOnly? DateCompleted { get; private set; }
// 	public int? Rating { get; private set; }
// 	public bool? Recommend { get; private set; }

// 	private Project() { }

// 	public static Project Create(
// 		string name,
// 		string? link,
// 		string? description,
// 		string? notes,
// 		ProjectStatus status,
// 		DateOnly? dateCompleted,
// 		int? rating,
// 		bool? recommend
// 	)
// 	{
// 		return new Project
// 		{
// 			Id = Guid.NewGuid().ToString("N").Substring(0, ProjectConstants.IdLength),
// 			Name = name,
// 			Status = status,
// 			Link = link,
// 			Description = description,
// 			Notes = notes,
// 			DateCompleted = dateCompleted,
// 			Rating = rating,
// 			Recommend = recommend,
// 		};
// 	}
// }

// public static class ProjectValidator
// {
// 	public static void ValidateId() { }
// 	public static void ValidateProject() { }
// }

// ----------------------------------------------------------------------------------- //
// Note: Exploration

// public static class ProjectStatusT
// {
// 	public const string Planning = "planning";
// 	public const string Building = "building";
// 	public const string Complete = "complete";
// }

// Refs
// - https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union
// - https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/unions
// public readonly union ProjectStatusU("planning", "building", "complete"); // invalid
