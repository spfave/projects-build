#:sdk Microsoft.NET.Sdk

var p = new Person
{
	Id = Guid.NewGuid(),
	FirstName = "  Cynthia   ",
	LastName = "      Bear   ",
};
Console.WriteLine($"p: {p}");

var pT = new PersonT
{
	Id = Guid.NewGuid(),
	FirstName = "  Cynthia   ",
	LastName = "      Bear   ",
	Age = 12,
};
Console.WriteLine($"pT: {pT}");

// ----------------------------------------------------------------------------------- //
// Types

internal record Person
{
	public required Guid Id { get; init; }
	public virtual required string FirstName { get; set; }
	public virtual required string LastName { get; set; }
	public string FullName => $"{FirstName} {LastName}";
	public int Age { get; set; }
}

internal sealed record PersonT : Person
{
	public override required string FirstName
	{
		get;
		set => field = value.Trim();
	}
	public override required string LastName
	{
		get;
		set => field = value.Trim();
	}
}
