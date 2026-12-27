// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace Willmsy.Result.AdHocError;



public record AdHocError {

	public string FilePath { get; }

	public int LineNumber { get; }

	public string MemberName { get; }

	public object InnerError { get; }

	public ImmutableArray<(string, object)> Context { get; }

	public string? Message { get; init; }



	public AdHocError(
		object innerError,
		string? message = null,
		[CallerFilePath] string filePath = "",
		[CallerLineNumber] int lineNumber = 0,
		[CallerMemberName] string memberName = "") {

		FilePath = filePath;
		LineNumber = lineNumber;
		MemberName = memberName;
		InnerError = innerError;
		Context = [];
		Message = message;
	}

	private AdHocError(
		object innerError,
		ImmutableArray<(string, object)> context,
		string? message = null,
		[CallerFilePath] string filePath = "",
		[CallerLineNumber] int lineNumber = 0,
		[CallerMemberName] string memberName = "") {

		FilePath = filePath;
		LineNumber = lineNumber;
		MemberName = memberName;
		InnerError = innerError;
		Context = context;
		Message = message;
	}



	public AdHocError With(object context, [CallerArgumentExpression(nameof(context))] string contextExpression = "") {

		// ReSharper disable ExplicitCallerInfoArgument
		return new(InnerError, Context.Add((contextExpression, context)), Message, FilePath, LineNumber, MemberName);
		// ReSharper restore ExplicitCallerInfoArgument
	}

	public AdHocError With(string contextDescription, object context) {

		// ReSharper disable ExplicitCallerInfoArgument
		return new(InnerError, Context.Add((contextDescription, context)), Message, FilePath, LineNumber, MemberName);
		// ReSharper restore ExplicitCallerInfoArgument
	}

}