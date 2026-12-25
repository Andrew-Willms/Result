using System.Runtime.CompilerServices;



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