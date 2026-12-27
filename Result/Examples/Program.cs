using System.Runtime.CompilerServices;
using Willmsy.Result.Generator;



Class1.Test1("test", "test1");
Class1.Test2([""""test"""", "test"]);


string test1 = "test1";
int test2 = 5;
Class1.Test2([test1, test2]);


public class Class1 {

	public static void Test1([CallerArgumentExpression("args")] string expression = "", params object[] args) {

		Console.WriteLine(expression);

	}

	public static void Test2(object[] args, [CallerArgumentExpression("args")] string expression = "") {

		Console.WriteLine(expression);

	}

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