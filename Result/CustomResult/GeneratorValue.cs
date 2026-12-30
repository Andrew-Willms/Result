using System;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Willmsy.Result.Generator;



internal union GeneratorValue(
	Diagnostic
);




public record GeneratorData {

	public INamedTypeSymbol Symbol { get; init; }

	public string Namespace { get; init; }

	public bool IsGlobalNameSpace { get; init; }

	public string DeclarationType { get; init; }

	public string ValueType { get; init; }

	public string ErrorTypes { get; init; }

	public string ErrorUnionTypes { get; init; }

	public GeneratorData(INamedTypeSymbol symbol, string @namespace, bool isGlobalNameSpace, string declarationType, string valueType, string errorTypes, string errorUnionTypes) {

		Symbol = symbol;
		Namespace = @namespace;
		IsGlobalNameSpace = isGlobalNameSpace;
		DeclarationType = declarationType;
		ValueType = valueType;
		ErrorTypes = errorTypes;
		ErrorUnionTypes = errorUnionTypes;
	}

	public static GeneratorData FromContext(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken) {

		string declarationType = (INamedTypeSymbol)context.TargetSymbol switch {
			{ IsUnion: true } => "union",
			{ IsRecord: true, IsValueType: true } => "record",
			{ IsRecord: true, IsValueType: false } => "record struct",
			{ TypeKind: TypeKind.Class } => "class",
			{ TypeKind: TypeKind.Struct } => "struct",
			_ => throw new InvalidOperationException()
		};

		if (context.TargetNode is not TypeDeclarationSyntax typeDeclaration ||
			context.TargetSymbol is not INamedTypeSymbol symbol) {
			return null;
		}

		if (!typeDeclaration.Modifiers.Any(SyntaxKind.PartialKeyword)) {
			return null;
		}

		// Example 1: Match the exact syntax declaration keyword
		string? declarationKind = typeDeclaration switch {
			ClassDeclarationSyntax => "class",
			StructDeclarationSyntax => "struct",
			//RecordDeclarationSyntax r when r.ClassOrStructKeyword.IsKind(SyntaxKind.StructKeyword) => "record struct",
			RecordDeclarationSyntax { ClassOrStructKeyword.RawKind: (int)SyntaxKind.StructKeyword } => "record struct",
			RecordDeclarationSyntax => "record",
			UnionDeclarationSyntax => "union",
			_ => null
		};


		return new(
			symbol: (INamedTypeSymbol)context.TargetSymbol,
			@namespace: context.TargetSymbol.ContainingNamespace.ToDisplayString(),
			isGlobalNameSpace: context.TargetSymbol.ContainingNamespace.IsGlobalNamespace,
			declarationType: declarationType,
			valueType: "",
			errorTypes: "",
			errorUnionTypes: ""
		);

		//return new(
		//	symbol: (INamedTypeSymbol)context.TargetSymbol,
		//	@namespace: context.TargetSymbol.ContainingNamespace.ToDisplayString(),
		//	declarationType: context.TargetSymbol.DeclaredAccessibility.ToString().ToLowerInvariant(),
		//	valueType: context.TargetSymbol.GetMembers().OfType<IPropertySymbol>().FirstOrDefault()?.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) ?? "object",
		//	errorTypes: string.Join(", ", context.TargetSymbol.GetMembers().OfType<IPropertySymbol>().Select(p => p.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))),
		//	errorUnionTypes: $"Error<{string.Join(", ", context.TargetSymbol.GetMembers().OfType<IPropertySymbol>().Select(p => p.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)))}>"
		//);

	}

}