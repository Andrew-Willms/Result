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

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should use an error union from
	/// <see href="https://nuget.org/Willmsy.Result">Willmsy.Result</see> as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(UseDefaultErrorUnion _) { }

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should use the specified type
	/// as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(UseProvidedErrorType _, Type type) { }

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should generate a new error union
	/// type to use as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(GenerateErrorUnion _, string? errorTypeName = null, bool makePartial = false) { }

	/// <summary>
	/// Denotes that <see href="https://nuget.org/Willmsy.Result.Generator">Willmsy.Result.Generator</see> should generate a new error union
	/// type that implements the specified interface to use as the error type for this result.
	/// </summary>
	internal GenerateResultAttribute(GenerateErrorUnionWithInterface _, Type type, string? errorTypeName = null, bool makePartial = false) { }

}