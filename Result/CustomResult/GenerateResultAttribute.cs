using System;

// ReSharper disable UnusedAutoPropertyAccessor.Local
// ReSharper disable UnusedMember.Global

namespace Willmsy.Result.Generator;



/// <summary>
/// Used to indicate that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should use an error union from
/// <see href="https://nuget.org/Willmsy.Result">Willmsy.Result</see> as the error type for a result.
/// </summary>
internal enum UseDefaultErrorUnion { Instance }

/// <summary>
/// Used to indicate that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should use a specified type
/// as the error type for a result.
/// </summary>
internal enum UseProvidedErrorType { Instance }

/// <summary>
/// Used to indicate that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should generate a new error union
/// type to use as the error type for a result.
/// </summary>
internal enum GenerateErrorUnion { Instance }

/// <summary>
/// Used to indicate that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should generate a new error union
/// type that implements a specified interface to use as the error type for a result.
/// </summary>
internal enum GenerateErrorUnionWithInterface { Instance }



/// <summary>
/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should generate code for this union.
/// The generated code will provide functionality similar to that of the result types in <see href="https://nuget.org/Willmsy.Result">Willmsy.Result</see>.
/// </summary>
[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class)]
internal sealed class GenerateResultAttribute : Attribute {

	private AttributeData Data { get; }

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should use an error union from
	/// <see href="https://nuget.org/Willmsy.Result">Willmsy.Result</see> as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(UseDefaultErrorUnion _) {

		Data = new UseDefaultErrorUnionData();
	}

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should use the specified type
	/// as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(UseProvidedErrorType _, Type type) {

		Data = new UseProvidedErrorTypeData {
			ErrorType = type
		};
	}

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should generate a new error union
	/// type to use as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(GenerateErrorUnion _, string? errorTypeName = null, bool makePartial = false) {

		Data = new GenerateErrorUnionData {
			ErrorTypeName = errorTypeName,
			MakePartial = makePartial
		};
	}

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should generate a new error union
	/// type that implements the specified interface to use as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(GenerateErrorUnionWithInterface _, Type type, string? errorTypeName = null, bool makePartial = false) {

		Data = new GenerateErrorUnionWithInterfaceData {
			Interface = type,
			ErrorTypeName = errorTypeName,
			MakePartial = makePartial
		};
	}



	private closed record AttributeData;

	private record UseDefaultErrorUnionData : AttributeData;

	private record UseProvidedErrorTypeData : AttributeData {

		internal required Type ErrorType { get; init; }

	}

	private record GenerateErrorUnionData : AttributeData {

		internal required string? ErrorTypeName { get; init; }

		internal required bool MakePartial { get; init; }

	}

	private record GenerateErrorUnionWithInterfaceData : AttributeData {

		internal required Type Interface { get; init; }

		internal required string? ErrorTypeName { get; init; }

		internal required bool MakePartial { get; init; }

	}

}