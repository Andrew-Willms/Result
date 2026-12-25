using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
// ReSharper disable UnusedUnionCase.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedType.Global

namespace Result.SuccessOr;



public readonly union Result(Success, Error);



public readonly union Result<TError>(Success, TError);



public readonly union Result
	<TError1, TError2>
	(Success, TError1, TError2) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2)
		};

		return true;
	}

}



public readonly union Result
	<TError1, TError2, TError3>
	(Success, TError1, TError2, TError3) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3)
		};

		return true;
	}

}



public readonly union Result
	<TError1, TError2, TError3, TError4>
	(Success, TError1, TError2, TError3, TError4) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4)
		};

		return true;
	}

}



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5>
	(Success, TError1, TError2, TError3, TError4, TError5) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
			TError1 error1 => new(error1),
			TError2 error2 => new(error2),
			TError3 error3 => new(error3),
			TError4 error4 => new(error4),
			TError5 error5 => new(error5)
		};

		return true;
	}

}



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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


public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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



public readonly union Result
	<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15, TError16>
	(Success, TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15, TError16) {

	/// <summary>
	/// Checks if this result represents an error and, if it does, outputs the error via <paramref name="error"/>.
	/// </summary>
	/// <param name="error">
	/// When this method returns, if this result represents an error, <paramref name="error"/> contains the error the result represents.
	/// The error is stored in a union of all the error types that this result can represent.
	/// When this method returns, if this result represents a <see cref="Success"/>, <paramref name="error"/> contains <see langword="default"/>.
	/// </param>
	/// <returns>
	/// <see langword="true"/> if this result represents an error, otherwise <see langword="false"/>.
	/// </returns>
	public bool IsError([NotNullWhen(true)] out Error<TError1, TError2, TError3, TError4, TError5, TError6, TError7, TError8, TError9, TError10, TError11, TError12, TError13, TError14, TError15, TError16>? error) {

		if (this is Success) {
			error = null;
			return false;
		}

		error = this switch {
			Success => throw new UnreachableException(),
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