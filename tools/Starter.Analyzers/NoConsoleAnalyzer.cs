using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Starter.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoConsoleAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "STARTER003";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        "Console and Debug belong to the entry point",
        "Move this {0} call into the entry point, or log through ILogger<T>",
        "Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Forbid console and debug output outside the entry point so diagnostics go through a logger.");

    private static readonly ImmutableArray<string> OutputTypeNames = ImmutableArray.Create(
        "System.Console",
        "System.Diagnostics.Debug");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(RegisterForCompilation);
    }

    private static void RegisterForCompilation(CompilationStartAnalysisContext context)
    {
        ImmutableHashSet<INamedTypeSymbol> outputTypes = OutputTypeNames
            .Select(context.Compilation.GetTypeByMetadataName)
            .OfType<INamedTypeSymbol>()
            .ToImmutableHashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);

        if (outputTypes.IsEmpty)
        {
            return;
        }

        IMethodSymbol? entryPoint = context.Compilation.GetEntryPoint(context.CancellationToken);

        context.RegisterOperationAction(
            operationContext => ReportOutsideEntryPoint(operationContext, outputTypes, entryPoint),
            OperationKind.Invocation,
            OperationKind.PropertyReference,
            OperationKind.EventReference,
            OperationKind.MethodReference);
    }

    private static void ReportOutsideEntryPoint(
        OperationAnalysisContext context,
        ImmutableHashSet<INamedTypeSymbol> outputTypes,
        IMethodSymbol? entryPoint)
    {
        ISymbol? member = context.Operation switch
        {
            IInvocationOperation invocation => invocation.TargetMethod,
            IMemberReferenceOperation reference => reference.Member,
            _ => null,
        };

        if (member?.ContainingType is { } type
            && outputTypes.Contains(type)
            && !IsWithin(context.ContainingSymbol, entryPoint))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), type.Name));
        }
    }

    private static bool IsWithin(ISymbol symbol, IMethodSymbol? entryPoint)
    {
        ISymbol current = symbol;

        while (current is IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction })
        {
            current = current.ContainingSymbol;
        }

        return SymbolEqualityComparer.Default.Equals(current, entryPoint);
    }
}
