// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedUnionCase.Global

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Willmsy.Result;



/// <summary>
/// A result representing a value of type <typeparamref name="TValue"/> or an error of type <see cref="Error"/>.
/// </summary>
public readonly union Result<TValue>(TValue, Error);



/// <summary>
/// A result representing a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError"/>.
/// </summary>
public readonly union Result<TValue, TError>(TValue, TError);



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/> or <typeparamref name="TError2"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2>
	(TValue, TError1, TError2) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, or <typeparamref name="TError3"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3>
	(TValue, TError1, TError2, TError3) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, or <typeparamref name="TError4"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4>
	(TValue, TError1, TError2, TError3, TError4) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, or <typeparamref name="TError5"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5>
	(TValue, TError1, TError2, TError3, TError4, TError5) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, or <typeparamref name="TError6"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, or <typeparamref name="TError7"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, or <typeparamref name="TError8"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, or <typeparamref name="TError9"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, <typeparamref name="TError9"/>, or <typeparamref name="TError10"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9),
			TError10 error10 => new(error10)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, <typeparamref name="TError9"/>, <typeparamref name="TError10"/>, or <typeparamref name="TError11"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9),
			TError10 error10 => new(error10),
			TError11 error11 => new(error11)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, <typeparamref name="TError9"/>, <typeparamref name="TError10"/>, <typeparamref name="TError11"/>, or <typeparamref name="TError12"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9),
			TError10 error10 => new(error10),
			TError11 error11 => new(error11),
			TError12 error12 => new(error12)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, <typeparamref name="TError9"/>, <typeparamref name="TError10"/>, <typeparamref name="TError11"/>, <typeparamref name="TError12"/>, or <typeparamref name="TError13"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9),
			TError10 error10 => new(error10),
			TError11 error11 => new(error11),
			TError12 error12 => new(error12),
			TError13 error13 => new(error13)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, <typeparamref name="TError9"/>, <typeparamref name="TError10"/>, <typeparamref name="TError11"/>, <typeparamref name="TError12"/>, <typeparamref name="TError13"/>, or <typeparamref name="TError14"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9),
			TError10 error10 => new(error10),
			TError11 error11 => new(error11),
			TError12 error12 => new(error12),
			TError13 error13 => new(error13),
			TError14 error14 => new(error14)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, <typeparamref name="TError9"/>, <typeparamref name="TError10"/>, <typeparamref name="TError11"/>, <typeparamref name="TError12"/>, <typeparamref name="TError13"/>, <typeparamref name="TError14"/>, or <typeparamref name="TError15"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9),
			TError10 error10 => new(error10),
			TError11 error11 => new(error11),
			TError12 error12 => new(error12),
			TError13 error13 => new(error13),
			TError14 error14 => new(error14),
			TError15 error15 => new(error15)
		};

		return true;
	}

}



/// <summary>
/// A type representing a success and a value of type <typeparamref name="TValue"/> or an error of type <typeparamref name="TError1"/>, <typeparamref name="TError2"/>, <typeparamref name="TError3"/>, <typeparamref name="TError4"/>, <typeparamref name="TError5"/>, <typeparamref name="TError6"/>, <typeparamref name="TError7"/>, <typeparamref name="TError8"/>, <typeparamref name="TError9"/>, <typeparamref name="TError10"/>, <typeparamref name="TError11"/>, <typeparamref name="TError12"/>, <typeparamref name="TError13"/>, <typeparamref name="TError14"/>, <typeparamref name="TError15"/>, or <typeparamref name="TError16"/>.
/// </summary>
public readonly union Result
	<TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15, TError16>
	(TValue, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15, TError16) {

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
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15, TError16>? error) {

		if (this is TValue) {
			error = null;
			return false;
		}

		error = this switch {
			TValue => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5),
			TError6 error6 => new(error6),
			TError7 error7 => new(error7),
			TError8 error8 => new(error8),
			TError9 error9 => new(error9),
			TError10 error10 => new(error10),
			TError11 error11 => new(error11),
			TError12 error12 => new(error12),
			TError13 error13 => new(error13),
			TError14 error14 => new(error14),
			TError15 error15 => new(error15),
			TError16 error16 => new(error16)
		};

		return true;
	}

}