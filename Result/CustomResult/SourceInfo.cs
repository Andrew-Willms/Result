using Microsoft.CodeAnalysis;

namespace Willmsy.Result.Generator;



internal record SourceInfo {

	internal required Location Location { get; init; }

	internal required INamedTypeSymbol TypeSymbol { get; init; }

	internal required DeclarationNode SyntaxNode { get; init; }

	internal required AttributeData AttributeData { get; init; }

}