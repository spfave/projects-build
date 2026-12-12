#:sdk Microsoft.NET.Sdk

using System.Diagnostics.CodeAnalysis;

TodoDemo.ClassDemo();
TodoDemo.RecordDemo();
TodoDemo.RecordStructDemo();

// ----------------------------------------------------------------------------------- //
// CLASS

// Standard class definition
internal sealed class TodoC
{
	public required int Id { get; init; } // `required` to enforce initialization of the property
	public required string Title { get; set; } // C# strings are ref types, default value is null. So must be `required` or nullable? to avoid compiler warning
	public string? Content { get; set; }
	public bool IsComplete { get; set; }

	// Need parameterless constructor to support pure property initialization syntax
	internal TodoC() { }

	// Attribute `SetsRequiredMembers` tells compiler the constructor will set all required members
	// otherwise the compiler will generate a warning for uninitialized required members.
	[SetsRequiredMembers]
	internal TodoC(int id, string title, string? content = default, bool isComplete = false)
	{
		Id = id;
		Title = title;
		Content = content;
		IsComplete = isComplete;
	}
}

/// <summary>
/// Primary constructor: valid but must pass to property to initialize, otherwise compiler warning
/// - for class, primary constructor parameters are available to the class body and initializers, but aren't automatically defined properties
/// </summary>
internal sealed class TodoCP(
	int Id,
	string Title,
	string? Content = default,
	bool IsComplete = false
)
{
	public int Id { get; init; } = Id;
	public string Title { get; set; } = Title;
	public string? Content { get; set; } = Content;
	public bool IsComplete { get; set; } = IsComplete;
}

/// <summary>
/// Member initialization only
/// </summary>
internal sealed class TodoCI
{
	public required int Id { get; init; }
	public required string Title { get; set; }
	public string? Content { get; set; }
	public bool IsComplete { get; set; }
};

// ----------------------------------------------------------------------------------- //
// RECORD / RECORD CLASS

/// <summary>
/// Primary constructor syntax
/// - uses defined positional construction parameters that are auto converted to `public required <type> <name> { get; init; }` properties
/// - does not support property initialization syntax
/// - good for simple records where all members are positional and init-only
/// </summary>
internal sealed record TodoRP(
	int Id,
	string Title,
	string? Content = default,
	bool IsComplete = false
);

/// <summary>
/// Member initialization syntax, equivalent to primary constructor syntax.
/// - uses explicit defined properties
/// - good for records needing non-positional members, custom init or access logic, optional members
/// - does not support primary constructor syntax unless a constructor is explicitly defined
/// </summary>
internal sealed record TodoRI
{
	public required int Id { get; init; } // `required` to enforce initialization of the property
	public required string Title { get; set; } // C# strings are ref types, default value is null. So must be `required` or nullable? to avoid compiler warning
	public string? Content { get; set; }
	public bool IsComplete { get; set; } // initialized to default value `false` if not set
}

/// <summary>
/// Hybrid primary constructor and member initialization syntax
/// </summary>
internal sealed record TodoRH(int Id, string Title)
{
	public string? Content { get; set; }
	public bool IsComplete { get; set; }

	internal TodoRH() // additional constructor to support parameterless form
		: this(0, string.Empty) { }
}

/// <summary>
/// Hybrid with no primary constructor, but explicit constructors
/// </summary>
internal sealed record TodoRHA
{
	public required int Id { get; init; }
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
	public static void ClassDemo()
	{
		// standard class definition
		var todoC1 = new TodoC(1, "title C1");
		// todoC1.Id = 10; // can't set, init only
		todoC1.Title = "title change";
		Console.WriteLine(
			$"todoCP1: TodoC {{ Id = {todoC1.Id}, Title = {todoC1.Title}, Content = {todoC1.Content}, IsComplete = {todoC1.IsComplete} }}"
		);
		var todoC2 = new TodoC(2, "title C2", isComplete: true);
		var todoC3 = new TodoC(3, "title PHA3") { Content = "content PHA3", IsComplete = true };
		var todoC4 = new TodoC { Id = 4, Title = "title PHA4" };

		// primary constructor
		var todoCP1 = new TodoCP(1, "title CP1", "content CP1");
		// todoCP1.Id = 10; // can't set, init only
		todoCP1.Title = "title change";
		todoCP1.IsComplete = true;
		var todoRC2 = new TodoCP(2, "title RP2");
		var todoRC3 = new TodoCP(3, "title RP3", IsComplete: true);
		// var todoCPi = new TodoCP{Id = 4,	Title = "title CP4",	Content = "content CP4" }; // invalid, requires primary construction parameters provided

		// member initialization
		var todoCI1 = new TodoCI { Id = 1, Title = "title RI1" };
		// todoCI1.Id = 10; // can't set, init only
		todoCI1.Title = "title change";
		todoCI1.IsComplete = true;
		// var todoCI2 = new TodoCI(Id = 2, Title = "title RI2"); // invalid: no constructor defined for TodoCI
	}

	public static void RecordDemo()
	{
		// primary constructor
		var todoRP1 = new TodoRP(1, "title RP1", "content RP1");
		// todoRP1.Id = 10; // can't set, all properties init only
		// todoRP1.Title = "title change";
		// todoRP1.IsComplete = true;
		Console.WriteLine($"todoRP1: {todoRP1}");
		var todoRP2 = new TodoRP(2, "title RP2");
		var todoRP3 = new TodoRP(3, "title RP3", IsComplete: true);
		// var todoRPi = new TodoRP{Id = 4, Title = "title RP4", Content = "content RP4"}; // invalid, requires primary construction parameters provided

		// member initialization
		var todoRI1 = new TodoRI { Id = 1, Title = "title RI1" };
		// todoRI1.Id = 10; // can't set, init only
		todoRI1.Title = "title change";
		todoRI1.IsComplete = true;
		// var todoRI2 = new TodoRI(Id = 2, Title = "title RI2"); // invalid: no constructor defined for TodoRI

		// hybrid constructor/member initialization
		var todoRH1 = new TodoRH(1, "title PHA1");
		// todoRH1.Id = 10; // can't set, init only
		todoRH1.Content = "content change";
		todoRH1.IsComplete = true;
		var todoRH2 = new TodoRH(2, "title PHA2") { Content = "content PHA2", IsComplete = true };
		var todoRHd = new TodoRH();

		var todoRHA1 = new TodoRHA(1, "title PHA1", "content PHA1", true);
		// todoRHA1.Id = 10; // can't set, init only
		todoRHA1.Title = "title change";
		todoRHA1.IsComplete = true;
		var todoRHA2 = new TodoRHA(2, "title PHA2", isComplete: true);
		var todoRHA3 = new TodoRHA(3, "title PHA3") { Content = "content PHA3", IsComplete = true };
		var todoRHA4 = new TodoRHA { Id = 4, Title = "title PHA4" };
	}

	public static void RecordStructDemo()
	{
		var todoId1 = new TodoId(1);
		todoId1.Id = 2;
		Console.WriteLine($"todoId1: {todoId1}");

		var todoIdR1 = new TodoIdR(1);
		// todoIdR1.Id = 2; // error, immutable readonly record struct
	}
}
