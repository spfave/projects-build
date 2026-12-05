using System.Diagnostics.CodeAnalysis;

namespace ProjectsBuild.Core.Domain;

// ----------------------------------------------------------------------------------- //
// CLASS

internal class TodoC { }

// ----------------------------------------------------------------------------------- //
// RECORD

/// <summary>
/// Primary constructor syntax
/// - uses defined positional construction parameters that are auto converted to `public required <type> <name> { get; init; }` properties
/// - does not support property initialization syntax
/// - good for simple records where all members are positional and init-only
/// </summary>
internal record TodoRP(int Id, string Title, string? Content = default, bool IsComplete = false);

/// <summary>
/// Member initialization syntax, equivalent to primary constructor syntax.
/// - uses explicit defined properties
/// - good for records needing non-positional members, custom init or access logic, optional members
/// - does not support primary constructor syntax unless a constructor is explicitly defined
/// </summary>
internal record TodoRI
{
	public required int Id { get; init; } // "required" to force initialization of the property
	public required string Title { get; set; } // C# strings are ref types, default value is null. So must be `required` or nullable? to avoid compiler warning
	public string? Content { get; set; }
	public bool IsComplete { get; set; } // initialized to default value `false` if not set
}

/// <summary>
//// Hybrid primary constructor and member initialization syntax
/// </summary>
internal record TodoRH(int Id, string Title)
{
	public string? Content { get; set; }
	public bool IsComplete { get; set; }

	internal TodoRH()
		: this(0, string.Empty) { }
}

/// <summary>
/// Hybrid with no primary constructor, but explicit constructors
/// </summary>
internal record TodoRHA
{
	public required int Id { get; set; }
	public required string Title { get; set; }
	public string? Content { get; set; }
	public bool IsComplete { get; set; }

	// Need parameterless constructor to support pure property initialization syntax
	internal TodoRHA() { }

	// Attribute `SetsRequiredMembers` tells compiler the constructor will set all required members
	// otherwise the compiler will generate a warning for uninitialized required members.
	[SetsRequiredMembers]
	internal TodoRHA(int id, string title, string? content = default, bool isComplete = false)
	{
		Id = id;
		Title = title;
		Content = content;
		IsComplete = isComplete;
	}
}

// ----------------------------------------------------------------------------------- //
// RECORD STRUCT

internal record struct TodoId(int Id); // default: mutable record struct

internal readonly record struct TodoIdR(int Id); // `readonly` overrides default, makes record struct immutable

// ----------------------------------------------------------------------------------- //
// DEMO

internal static class TodoDemo
{
	static void ClassDemo() { }

	static void RecordDemo()
	{
		// primary constructor
		var todoRP1 = new TodoRP(1, "title RP1", "content RP1");
		var todoRP2 = new TodoRP(2, "title RP2");
		var todoRP3 = new TodoRP(3, "title RP3", IsComplete: true);
		// var todoRPi = new TodoRP{Id = 3, Title = "title rp3", Content = "content rp3"}; // invalid

		// member initialization
		var todoRI1 = new TodoRI { Id = 1, Title = "title RI1" };
		// var todoRI2 = new TodoRI(Id = 2, Title = "title RI2"); // invalid: no constructor defined for TodoRI

		// hybrid constructor/member initialization
		var todoRH1 = new TodoRH(1, "title PHA1");
		var todoRH2 = new TodoRH(2, "title PHA2") { Content = "content PHA2", IsComplete = true };
		var todoRHd = new TodoRH();

		var todoRHA1 = new TodoRHA(1, "title PHA1", "content PHA1", true);
		var todoRHA2 = new TodoRHA(2, "title PHA2", isComplete: true);
		var todoRHA3 = new TodoRHA(3, "title PHA3") { Content = "content PHA3", IsComplete = true };
		var todoRHA4 = new TodoRHA { Id = 4, Title = "title PHA4" };
	}

	static void RecordStructDemo()
	{
		var todoId1 = new TodoId(1);
		todoId1.Id = 2;

		var todoIdR1 = new TodoIdR(1);
		// todoIdR1.Id = 2; // error, immutable readonly record struct
	}
}
