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

		IncrementalValuesProvider<GeneratorValue> pipeline = context.SyntaxProvider.ForAttributeWithMetadataName(
			fullyQualifiedMetadataName: "Willmsy.Result.Generator.GenerateResultAttribute",
			predicate: NodeTypePredicate,
			transform: ContextTransform);

		context.RegisterSourceOutput(pipeline, GenerationAction);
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

		if (GetSourceInfo(context).IsError(out Diagnostic? sourceInfoError, out SourceInfo? sourceInfo)) {
			return sourceInfoError;
		}

		if (GetGeneratorTypeName(sourceInfo).IsError(out Diagnostic? errorTypeNameError, out string? generatorType)) {
			return errorTypeNameError;
		}

		if (GetAttributeArgs(sourceInfo, generatorType).IsError(out Diagnostic? generatorValuesError, out AttributeArgs? arguments)) {
			return generatorValuesError;
		}

		return GetGeneratorValue(sourceInfo, arguments);
	}

	private static TransformResult<SourceInfo> GetSourceInfo(GeneratorAttributeSyntaxContext context) {

		Location location = context.TargetNode.GetLocation();

		if (context.TargetSymbol is not INamedTypeSymbol typeSymbol) {
			return Diagnostics.SourceInfo.NotNamedTypeSymbol(location);
		}

		DeclarationNode typeDeclaration;
		switch (context.TargetNode) {
			case UnionDeclarationSyntax unionDeclarationSyntax:
				typeDeclaration = unionDeclarationSyntax;
				break;
			case StructDeclarationSyntax structDeclarationSyntax:
				typeDeclaration = structDeclarationSyntax;
				break;
			case ClassDeclarationSyntax classDeclarationSyntax:
				typeDeclaration = classDeclarationSyntax;
				break;
			case RecordDeclarationSyntax recordDeclarationSyntax:
				typeDeclaration = recordDeclarationSyntax;
				break;
			default:
				return Diagnostics.SourceInfo.NotValidDeclaration(location);
		}

		if (!((TypeDeclarationSyntax)typeDeclaration).Modifiers.Any(SyntaxKind.PartialKeyword)) {
			return Diagnostics.SourceInfo.MissingPartialRule(location, typeSymbol.Name);
		}

		if (context.Attributes.Length == 0) {
			return Diagnostics.SourceInfo.NoAttributeData(location, typeSymbol.Name);
		}

		if (context.Attributes.Length > 1) {
			return Diagnostics.SourceInfo.DuplicateAttributeData(location, typeSymbol.Name);
		}

		AttributeData attributeData = context.Attributes[0];

		return new SourceInfo {
			Location = location,
			TypeSymbol = typeSymbol,
			SyntaxNode = typeDeclaration,
			AttributeData = attributeData
		};
	}

	private static TransformResult<string> GetGeneratorTypeName(SourceInfo sourceInfo) {

		AttributeData attributeData = sourceInfo.AttributeData;
		Location location = sourceInfo.Location;

		if (attributeData.ConstructorArguments.Length == 0) {
			return Diagnostics.GeneratorType.NoGeneratorTypeArgument(location);
		}

		TypedConstant errorType = attributeData.ConstructorArguments[0];

		if (errorType.IsNull) {
			return Diagnostics.GeneratorType.GeneratorTypeIsNull(location);
		}

		if (errorType.Type is null) {
			return Diagnostics.GeneratorType.GeneratorTypeIsInvalid(location);
		}

		return errorType.Type.Name;
	}

	private static TransformResult<AttributeArgs> GetAttributeArgs(SourceInfo sourceInfo, string generatorType) {

		switch (generatorType) {

			case "UseDefaultErrorUnion":
				return new GenerateResultUsingDefaultErrorUnion();

			case "UseProvidedErrorType": {

				object? errorTypeRaw = sourceInfo.AttributeData.ConstructorArguments[1].Value;

				if (errorTypeRaw is null) {
					return Diagnostics.AttributeArguments.UseProvidedErrorType.ProvidedTypeMustNotBeNull(sourceInfo.Location);
				}

				if (errorTypeRaw is not Type type) {
					return Diagnostics.AttributeArguments.UseProvidedErrorType.ProvidedTypeMustBeAType(sourceInfo.Location);
				}

				return new GenerateResultUsingProvidedErrorType(type);
			}

			case "GenerateErrorUnion": {

				object? errorTypeName = sourceInfo.AttributeData.ConstructorArguments[1].Value;
				if (errorTypeName is not null or string) {
					return Diagnostics.AttributeArguments.GenerateErrorUnion.ErrorTypeNameMustBeAString(sourceInfo.Location);
				}

				object? makePartialRaw = sourceInfo.AttributeData.ConstructorArguments[2].Value;
				if (makePartialRaw is not bool makePartial) {
					return Diagnostics.AttributeArguments.GenerateErrorUnion.MakePartialMustBeABool(sourceInfo.Location);
				}

				return new GenerateResultAndNewErrorUnion((string?)errorTypeName, makePartial);
			}

			case "GenerateErrorUnionWithInterface": {

				object? errorTypeRaw = sourceInfo.AttributeData.ConstructorArguments[1].Value;

				if (errorTypeRaw is null) {
					return Diagnostics.AttributeArguments.GenerateErrorUnionWithInterface.ProvidedTypeMustNotBeNull(sourceInfo.Location);
				}

				if (errorTypeRaw is not Type type) {
					return Diagnostics.AttributeArguments.GenerateErrorUnionWithInterface.ProvidedTypeMustBeAType(sourceInfo.Location);
				}

				object? errorTypeName = sourceInfo.AttributeData.ConstructorArguments[1].Value;
				if (errorTypeName is not null or string) {
					return Diagnostics.AttributeArguments.GenerateErrorUnionWithInterface.ErrorTypeNameMustBeAString(sourceInfo.Location);
				}

				object? makePartialRaw = sourceInfo.AttributeData.ConstructorArguments[2].Value;
				if (makePartialRaw is not bool makePartial) {
					return Diagnostics.AttributeArguments.GenerateErrorUnionWithInterface.MakePartialMustBeABool(sourceInfo.Location);
				}

				return new GenerateResultAndNewErrorUnionWithInterface(type, (string?)errorTypeName, makePartial);
			}

			case "":
				return Diagnostics.GeneratorType.GeneratorTypeIsUnNamed(sourceInfo.Location);

			default:
				return Diagnostics.GeneratorType.GeneratorTypeIsNotSupported(sourceInfo.Location, generatorType);
		}
	}

	private static GeneratorValue GetGeneratorValue(SourceInfo sourceInfo, AttributeArgs args) {
		









	}

	private static void GenerationAction(SourceProductionContext sourceProductionContext, GeneratorValue value) {

		if (value is Diagnostic diagnostic) {
			sourceProductionContext.ReportDiagnostic(diagnostic);
			return;
		}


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