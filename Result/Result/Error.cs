// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace Willmsy.Result;



/// <summary>
/// A simple error with an optional message.
/// Intended to be used in applications where strongly typed errors are not needed,
/// minimal context needs to be stored with the error, and defining custom error types is undesirable.
/// </summary>
public readonly record struct Error {

	/// <summary>
	/// Initializes a new instance of <see cref="Error"/> with a <see langword="null"/> <see cref="Message">Message</see>.
	/// </summary>
	public Error() { }

	/// <summary>
	/// Initializes a new instance of <see cref="Error"/> with the specified message.
	/// </summary>
	/// <param name="message">A message describing the error.</param>
	public Error(string message) {
		Message = message;
	}

	/// <summary>
	/// An optional message describing the error.
	/// </summary>
	public string? Message { get; init; }

}