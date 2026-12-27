using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Willmsy.Result.Generator;



[Generator]
public sealed class ResultGenerator : IIncrementalGenerator {

	public void Initialize(IncrementalGeneratorInitializationContext context) {

		string attributeSource = LoadEmbeddedSource("GenerateResultAttribute.cs");
		SourceText sourceText = SourceText.From(attributeSource, Encoding.UTF8);
		context.RegisterPostInitializationOutput(ctx => ctx.AddSource("GenerateResultAttribute.g.cs", sourceText));

		IncrementalValuesProvider<GeneratorValue> candidates = context.SyntaxProvider.ForAttributeWithMetadataName(
			fullyQualifiedMetadataName: "Willmsy.Result.Generator.GenerateResultAttribute",
			predicate: NodeTypePredicate,
			transform: GeneratorValue.FromContext);

		context.RegisterSourceOutput(candidates, GenerationAction);
	}

	private static string LoadEmbeddedSource(string fileName) {

		Assembly assembly = typeof(ResultGenerator).Assembly;

		string? resourceName = assembly
			.GetManifestResourceNames()
			.SingleOrDefault(name => name.EndsWith($".{fileName}", StringComparison.Ordinal) || name == fileName);

		if (resourceName is null) {
			throw new InvalidOperationException($"Embedded resource '{fileName}' was not found.");
		}

		using Stream? stream = assembly.GetManifestResourceStream(resourceName);
		if (stream is null) {
			throw new InvalidOperationException($"Could not open stream for '{resourceName}'.");
		}

		using StreamReader reader = new(stream, Encoding.UTF8);
		return reader.ReadToEnd();
	}

	private static bool NodeTypePredicate(SyntaxNode node, CancellationToken cancellationToken) {
		return node is UnionDeclarationSyntax or StructDeclarationSyntax or ClassDeclarationSyntax or RecordDeclarationSyntax;
	}

	private static GeneratorValue ContextTransform(GeneratorAttributeSyntaxContext context, CancellationToken _) {

	}

	private static void GenerationAction(SourceProductionContext sourceProductionContext, GeneratorValue value) {

		INamedTypeSymbol typeSymbol = value.Symbol;

		ImmutableArray<ITypeSymbol> cases = typeSymbol.UnionCaseTypes;
		if (cases.Length < 2) {
			return;
		}

		string declarationType = typeSymbol switch {
			{ IsUnion: true } => "union",
			{ IsRecord: true, IsValueType: true } => "record",
			{ IsRecord: true, IsValueType: false } => "record struct",
			{ TypeKind: TypeKind.Class } => "class",
			{ TypeKind: TypeKind.Struct } => "struct",
			_ => throw new InvalidOperationException()
		};

		string valueType = cases[0].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
		string[] errorTypes = cases.Skip(1)
			.Select(t => t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))
			.ToArray();

		string errorUnionType = $"Error<{string.Join(", ", errorTypes)}>";

		string switchArms = string.Join(",\r\n\t\t\t", errorTypes.Select((errorType, i) => $"{errorType} error{i + 1} => new(error{i + 1})"));

		string? nameSpace = typeSymbol.ContainingNamespace.IsGlobalNamespace
			? null
			: typeSymbol.ContainingNamespace.ToDisplayString();

		StringBuilder stringBuilder = new();

		stringBuilder.AppendLine("using System.Diagnostics;");
		stringBuilder.AppendLine("using System.Diagnostics.CodeAnalysis;");
		stringBuilder.AppendLine("using Willmsy.Result;");

		if (nameSpace is not null) {
			stringBuilder.AppendLine($"namespace {nameSpace};");
		}

		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();

		stringBuilder.AppendLine(
			$$"""
			partial {{declarationType}} {{typeSymbol.Name}} {
				
				/// <summary>
				/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
				/// </summary>
				/// <param name="error">
				/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
				/// The error is stored in a union of all the error types that this result can represent.
				/// When this method returns, if this result represents a valid value, <paramref name="error"/> contains <see langword="default"/>.
				/// </param>
				/// <returns>
				/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
				/// </returns>
				public bool IsError([NotNullWhen(true)] out {{errorUnionType}}? error) {
				   
				   	if (this is {{valueType}}) {
				   		error = null;
				   		return false;
				   	}
				   
				   	error = this switch {
				   		{{valueType}} => throw new UnreachableException(),
				   		{{switchArms}}
				   	};
				   
				   	return true;
				   }

			}
			""");

		sourceProductionContext.AddSource($"{typeSymbol.Name}.g.cs", SourceText.From(stringBuilder.ToString(), Encoding.UTF8));
	}
}



public record GeneratorValue {

	public INamedTypeSymbol Symbol { get; init; }

	public string Namespace { get; init; }

	public bool IsGlobalNameSpace { get; init; }

	public string DeclarationType { get; init; }

	public string ValueType { get; init; }

	public string ErrorTypes { get; init; }

	public string ErrorUnionTypes { get; init; }

	public GeneratorValue(INamedTypeSymbol symbol, string @namespace, bool isGlobalNameSpace, string declarationType, string valueType, string errorTypes, string errorUnionTypes) {

		Symbol = symbol;
		Namespace = @namespace;
		IsGlobalNameSpace = isGlobalNameSpace;
		DeclarationType = declarationType;
		ValueType = valueType;
		ErrorTypes = errorTypes;
		ErrorUnionTypes = errorUnionTypes;
	}

	public static GeneratorValue FromContext(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken) {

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



