#:sdk Microsoft.NET.Sdk

using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

var t1 = new Todo { Title = "Test1", Description = "d1" };
Demo.ValidateTodo(t1);

var t2 = new Todo
{
	Title = "   Test1   ",
	Title2 = "   Test1   ",
	Description = "d",
	Priority = 5,
};
Demo.ValidateTodo(t2);

// ----------------------------------------------------------------------------------- //
// Types

internal sealed record Todo
{
	[Required, StringLength(10, MinimumLength = 2)]
	public required string Title { get; set; }

	[StringLength(10, MinimumLength = 2)]
	public string? Title2
	{
		get;
		set => field = value?.Trim();
	}

	[Required, MinLength(2)]
	[UnconditionalSuppressMessage(
		"Trimming",
		"IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code",
		Justification = "MinLengthAttribute validates this string directly; it does not use the reflective Count fallback."
	)]
	public required string Description { get; set; }

	[Range(0, 3)]
	public int Priority { get; set; }
}

internal static class Demo
{
	internal static void ValidateTodo(Todo todo)
	{
		var validationErrors = new List<ValidationResult>();
#pragma warning disable IL2026 // Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code
		bool isValid = Validator.TryValidateObject(
			todo,
			new ValidationContext(todo) { DisplayName = nameof(Todo) },
			validationErrors,
			true
		);
#pragma warning restore IL2026 // Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code

		Console.WriteLine();
		Console.WriteLine($"todo: {todo}");
		Console.WriteLine($"isValid: {isValid}");
		Console.WriteLine($"validationErrors: {validationErrors}");
		foreach (ValidationResult e in validationErrors)
		{
			Console.WriteLine(e.ErrorMessage);

			foreach (string memberName in e.MemberNames)
			{
				Console.WriteLine($"  Property: {memberName}");
			}
		}

		// Validator.ValidateObject(todo, new ValidationContext(todo), true);
	}
}
