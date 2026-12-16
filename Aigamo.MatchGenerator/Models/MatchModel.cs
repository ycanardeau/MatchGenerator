namespace Aigamo.MatchGenerator.Models;

// Name is the derived type's simple name, used for the parameter suffix (onSingle).
// TypeName is qualified by containing types (MaritalStatus.Single for nested cases) so
// the generated extension class, which lives outside the base type, can reference it.
internal sealed record DerivedType(string Name, string TypeName);

// ExtensionClassName is the generated class's name: the target's name, prefixed by its
// containing types for a nested target (Container_MaritalStatusMatchExtensions), so two
// nested targets with the same name in one namespace (AddProduct.Error, ChangePrice.Error)
// get two classes. The hint name adds the namespace, so targets with the same name in
// different namespaces get two files.
// TypeName is qualified by containing types (Container.MaritalStatus for a nested target)
// so the generated extension class, which lives outside the target, can reference it.
[GenerateMatch]
internal closed record MatchModel
{
	public string HintName { get; }

	private MatchModel(string? @namespace, string extensionClassName)
	{
		HintName = @namespace is null
			? $"{extensionClassName}.g.cs"
			: $"{@namespace}.{extensionClassName}.g.cs";
	}

	internal sealed record Enum(
		string ExtensionClassName,
		string TypeName,
		string? Namespace,
		string Accessibility,
		string[] TypeParameters,
		string[] Members
	) : MatchModel(Namespace, ExtensionClassName);

	internal sealed record Union(
		string ExtensionClassName,
		string TypeName,
		string? Namespace,
		string Accessibility,
		string[] TypeParameters,
		DerivedType[] DerivedTypes
	) : MatchModel(Namespace, ExtensionClassName);
}
