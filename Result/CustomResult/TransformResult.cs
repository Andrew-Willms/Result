using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis;

namespace Willmsy.Result.Generator;



internal readonly union TransformResult<TValue>(TValue, Diagnostic) where TValue : class {

	internal bool IsError([NotNullWhen(true)] out Diagnostic? error, [NotNullWhen(false)] out TValue? value) {

		switch (this) {

			case TValue unionValue:
			error = null;
			value = unionValue;
			return false;

			case Diagnostic diagnosticError:
				error = diagnosticError;
				value = null;
				return true;

			case null:
				throw new InvalidOperationException("Union value is null.");
		}
	}

}