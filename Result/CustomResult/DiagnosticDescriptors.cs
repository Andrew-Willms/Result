using Microsoft.CodeAnalysis;

namespace Willmsy.Result.Generator;



internal static class Diagnostics {

	internal static class SourceInfo {

		internal static Diagnostic NotNamedTypeSymbol(Location location) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_001",
				title: "Not INamedTypeSymbol",
				messageFormat: "The target symbol of [GenerateResult] must be a named type symbol.",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location);
		}

		internal static Diagnostic NotValidDeclaration(Location location) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_002",
				title: "Not valid declaration",
				messageFormat: "The target node of [GenerateResult] must be a union, class, struct, or record declaration.",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location);
		}

		internal static Diagnostic MissingPartialRule(Location location, string typeName) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_003",
				title: "Type must be partial",
				messageFormat: "Type '{0}' must be declared as partial to use [GenerateResult].",
				category: "Usage",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location, typeName);
		}

		internal static Diagnostic NoAttributeData(Location location, string typeName) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_004",
				title: "No attribute data",
				messageFormat: "Type '{0}' has no attribute data for [GenerateResult].",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location, typeName);
		}

		internal static Diagnostic DuplicateAttributeData(Location location, string typeName) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_005",
				title: "Duplicate attribute data",
				messageFormat: "Type '{0}' has duplicate attribute data for [GenerateResult].",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location, typeName);
		}

	}

	internal static class GeneratorType {

		internal static Diagnostic NoGeneratorTypeArgument(Location location) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_006",
				title: "No error type argument",
				messageFormat: "[GenerateResult] must have an 'errorType' argument.",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location);
		}

		internal static Diagnostic GeneratorTypeIsNull(Location location) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_007",
				title: "Error type is null",
				messageFormat: "The 'errorType' argument for [GenerateResult] must not be null.",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location);
		}

		internal static Diagnostic GeneratorTypeIsInvalid(Location location) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_008",
				title: "Error type is invalid",
				messageFormat: "The 'errorType' argument for [GenerateResult] is invalid.",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location);
		}

		internal static Diagnostic GeneratorTypeIsUnNamed(Location location) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_009",
				title: "Error type is unnamed",
				messageFormat: "The 'errorType' argument for [GenerateResult] has no name.",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location);
		}

		internal static Diagnostic GeneratorTypeIsNotSupported(Location location, string errorTypeName) {

			DiagnosticDescriptor descriptor = new(
				id: "RESGEN_010",
				title: "Error type is not supported",
				messageFormat: "The 'errorType' argument for [GenerateResult] is of type '{0}' which is not supported.",
				category: "ShouldBeUnreachable",
				defaultSeverity: DiagnosticSeverity.Error,
				isEnabledByDefault: true);

			return Diagnostic.Create(descriptor, location, errorTypeName);
		}

	}

	internal static class AttributeArguments {

		internal static class UseProvidedErrorType {

			internal static Diagnostic ProvidedTypeMustNotBeNull(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_011",
					title: "The provided error type is null",
					messageFormat: "The 'type' argument for [GenerateResult(UseProvidedErrorType.Instance)] must not be null.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

			internal static Diagnostic ProvidedTypeMustBeAType(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_012",
					title: "The provided error type is not a type",
					messageFormat: "The 'type' argument for [GenerateResult(UseProvidedErrorType.Instance)] must be of type a type.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

		}

		internal static class GenerateErrorUnion {

			internal static Diagnostic ErrorTypeNameMustBeAString(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_013",
					title: "'errorTypeName' must be a string",
					messageFormat: "The 'errorTypeName' argument for [GenerateResult(GenerateErrorUnion.Instance)] must be a string.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

			internal static Diagnostic MakePartialMustBeABool(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_014",
					title: "'makePartial' must be a bool",
					messageFormat: "The 'makePartial' argument for [GenerateResult(GenerateErrorUnion.Instance)] must be a bool.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

		}

		internal static class GenerateErrorUnionWithInterface {

			internal static Diagnostic ProvidedTypeMustNotBeNull(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_015",
					title: "The provided error type is null",
					messageFormat: "The 'type' argument for [GenerateResult(GenerateErrorUnionWithInterface.Instance)] must not be null.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

			internal static Diagnostic ProvidedTypeMustBeAType(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_016",
					title: "The provided error type is not a type",
					messageFormat: "The 'type' argument for [GenerateResult(GenerateErrorUnionWithInterface.Instance)] must be of type a type.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

			internal static Diagnostic ErrorTypeNameMustBeAString(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_017",
					title: "'errorTypeName' must be a string",
					messageFormat: "The 'errorTypeName' argument for [GenerateResult(GenerateErrorUnionWithInterface.Instance)] must be a string.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

			internal static Diagnostic MakePartialMustBeABool(Location location) {

				DiagnosticDescriptor descriptor = new(
					id: "RESGEN_018",
					title: "'makePartial' must be a bool",
					messageFormat: "The 'makePartial' argument for [GenerateResult(GenerateErrorUnionWithInterface.Instance)] must be a bool.",
					category: "ShouldBeUnreachable",
					defaultSeverity: DiagnosticSeverity.Error,
					isEnabledByDefault: true);

				return Diagnostic.Create(descriptor, location);
			}

		}

	}



}