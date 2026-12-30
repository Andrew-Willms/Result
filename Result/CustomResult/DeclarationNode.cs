using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Willmsy.Result.Generator;



internal readonly union DeclarationNode(
	UnionDeclarationSyntax,
	StructDeclarationSyntax,
	ClassDeclarationSyntax,
	RecordDeclarationSyntax,
	RecordS
) {

	public static implicit operator TypeDeclarationSyntax(DeclarationNode node) {
		return (TypeDeclarationSyntax) node.Value;
	}

}