using System;

namespace Willmsy.Result.Generator;



internal closed record AttributeArgs;



internal record GenerateResultUsingDefaultErrorUnion : AttributeArgs;



internal record GenerateResultUsingProvidedErrorType : AttributeArgs {

	internal Type Type { get; }

	public GenerateResultUsingProvidedErrorType(Type type) {
		Type = type;
	}

}



internal record GenerateResultAndNewErrorUnion : AttributeArgs {

	internal string? ErrorTypeName { get; }

	internal bool MakePartial { get; }

	public GenerateResultAndNewErrorUnion(string? errorTypeName, bool makePartial) {
		ErrorTypeName = errorTypeName;
		MakePartial = makePartial;
	}

}



internal record GenerateResultAndNewErrorUnionWithInterface : AttributeArgs {

	internal Type Type { get; }

	internal string? ErrorTypeName { get; }

	internal bool MakePartial { get; }

	public GenerateResultAndNewErrorUnionWithInterface(Type type, string? errorTypeName, bool makePartial) {
		Type = type;
		ErrorTypeName = errorTypeName;
		MakePartial = makePartial;
	}

}