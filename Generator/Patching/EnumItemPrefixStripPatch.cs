using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Generator.Patching;

internal class EnumItemPrefixStripPatch(string[] prefixes) : MyPostPatch
{
    protected override bool ShouldProcess(string file) => file.Contains("Enums");

    protected override CompilationUnitSyntax ProcessRoot(CompilationUnitSyntax root)
    {
        var rewriter = new EnumItemPrefixStripRewriter(prefixes);
        return rewriter.Visit(root) as CompilationUnitSyntax ?? root;
    }

    private sealed class EnumItemPrefixStripRewriter(string[] prefixes) : CSharpSyntaxRewriter
    {
        public override SyntaxNode? VisitEnumDeclaration(EnumDeclarationSyntax node)
        {
            var mapping = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var member in node.Members)
            {
                var original = member.Identifier.Text;
                var stripped = Strip(original);
                if (stripped != original && stripped.Length > 0)
                    mapping[original] = stripped;
            }

            if (mapping.Count == 0)
                return base.VisitEnumDeclaration(node);

            var newMembers = new List<EnumMemberDeclarationSyntax>(node.Members.Count);
            foreach (var member in node.Members)
            {
                var m = member;

                if (mapping.TryGetValue(m.Identifier.Text, out var newName))
                {
                    m = m.WithIdentifier(SyntaxFactory.Identifier(
                        m.Identifier.LeadingTrivia, newName, m.Identifier.TrailingTrivia));
                }

                if (m.EqualsValue is not null)
                {
                    var valueRewriter = new IdentifierNameRewriter(mapping);
                    m = m.WithEqualsValue(
                        (EqualsValueClauseSyntax)valueRewriter.Visit(m.EqualsValue));
                }

                newMembers.Add(m);
            }

            var separated = SyntaxFactory.SeparatedList(newMembers, node.Members.GetSeparators());
            node = node.WithMembers(separated);
            return base.VisitEnumDeclaration(node);
        }

        private string Strip(string name)
        {
            foreach (var p in prefixes)
            {
                if (p.Length > 0 && name.StartsWith(p, StringComparison.Ordinal))
                    return name[p.Length..];
            }
            return name;
        }

        private sealed class IdentifierNameRewriter(Dictionary<string, string> mapping)
            : CSharpSyntaxRewriter
        {
            public override SyntaxNode? VisitIdentifierName(IdentifierNameSyntax node)
            {
                if (mapping.TryGetValue(node.Identifier.Text, out var newName))
                {
                    return node.WithIdentifier(SyntaxFactory.Identifier(
                        node.Identifier.LeadingTrivia, newName, node.Identifier.TrailingTrivia));
                }
                return base.VisitIdentifierName(node);
            }
        }
    }
}