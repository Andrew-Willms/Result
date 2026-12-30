using System.Runtime.CompilerServices;using Willmsy.Result;
using Willmsy.Result.Generator;







Result<int, string, Type> result = Foo();
if (result.IsError(out Error<string, Type>? error)) {
	Console.WriteLine(error.GetType());
	return;
}

Console.WriteLine(error.GetType());



Result<int, string, Type> Foo() {
	return 1;
}



public class TheWorldExplodedError;

public class MyComputerDiedError;

[GenerateResult(UseDefaultErrorUnion.Instance)]
public readonly partial union MyOperationResult1(int, TheWorldExplodedError, MyComputerDiedError);

[GenerateResult(GenerateErrorUnion.Instance)]
public readonly partial union MyOperationResult2(int, TheWorldExplodedError, MyComputerDiedError);








[Union]
public class UnionClass : BaseClass, IUnion {

	public object? Value { get; }

	public UnionClass(int value) : base("UnionClass") => Value = value;
	public UnionClass(Exception error) : base("UnionClass") => Value = error;

	public static implicit operator UnionClass(int value) => new(value);
	public static implicit operator UnionClass(Exception error) => new(error);

}

public class BaseClass {

	public BaseClass(string foo) {

	}

}


// analyzer to error if not partial
// analyzer to error if there aren't at least 2 error cases
// analyzer to suggest readonly