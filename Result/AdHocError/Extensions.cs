// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedType.Global

using System.Runtime.CompilerServices;

namespace Willmsy.Result.AdHocError;



public static class AdHocErrorExtensions {

	public static AdHocError WrapAdHoc(
		this object error,
		string? message = null,
		[CallerFilePath] string filePath = "",
		[CallerLineNumber] int lineNumber = 0,
		[CallerMemberName] string memberName = "") {

		return new(error, message, filePath, lineNumber, memberName);
	}

	public static AdHocError<TError> WrapAdHoc<TError>(
		this TError error,
		string? message = null,
		[CallerFilePath] string filePath = "",
		[CallerLineNumber] int lineNumber = 0,
		[CallerMemberName] string memberName = "") {

		return new(error, message, filePath, lineNumber, memberName);
	}

}