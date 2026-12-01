using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Starter.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoDynamicAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "STARTER002";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        "dynamic is not allowed",
        "Replace dynamic with a precise type, or take object and narrow it with pattern matching",
        "Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Forbid dynamic so every value keeps a compile-time type.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(ReportDynamic, SyntaxKind.IdentifierName);
    }

    private static void ReportDynamic(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is IdentifierNameSyntax { Identifier.ValueText: "dynamic" } name
            && context.SemanticModel.GetTypeInfo(name, context.CancellationToken).Type is { TypeKind: TypeKind.Dynamic })
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, name.GetLocation()));
        }
    }
}
