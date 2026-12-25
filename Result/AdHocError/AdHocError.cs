using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Result;

namespace AdHocError;



public record AdHocError : Error {

	public string FilePath { get; }

	public int LineNumber { get; }

	public string MemberName { get; }

	public Error InnerError { get; }

	public ImmutableArray<(string, object)> Context { get; }

	public string? Message { get; init; }



	public AdHocError(
		Error innerError,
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
		Error innerError,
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


public static class ErrorExtensions {

	public static AdHocError WrapAdHoc(
		this Error error,
		string? message = null,
		[CallerFilePath] string filePath = "",
		[CallerLineNumber] int lineNumber = 0,
		[CallerMemberName] string memberName = "") {

		return new(error, message, filePath, lineNumber, memberName);
	}

}