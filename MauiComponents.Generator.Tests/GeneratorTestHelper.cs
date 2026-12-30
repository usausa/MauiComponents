namespace MauiComponents.Generator.Tests;

using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using SourceGenerateHelper.Testing;

internal static class GeneratorTestHelper
{
    public const string Attributes =
        """
        using System;

        namespace MauiComponents
        {
            [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
            public sealed class PopupAttribute : Attribute
            {
                public PopupAttribute(object id)
                {
                    Id = id;
                }

                public object Id { get; }
            }

            [AttributeUsage(AttributeTargets.Method)]
            public sealed class PopupSourceAttribute : Attribute
            {
            }
        }
        """;

    private static GeneratorTestRunner Runner => GeneratorTestRunner
        .For<PopupGenerator>()
        .WithLanguageVersion(LanguageVersion.CSharp14)
        .WithDiagnosticPrefix("MC");

    public static IReadOnlyList<Diagnostic> GetDiagnostics(string source) => Runner.GetDiagnostics(source);

    public static IReadOnlyList<Diagnostic> GetDiagnosticsAll(string source) => Runner.GetDiagnosticsAll(source);

    public static string GetGeneratedSource(string source) => Runner.GetGeneratedSource(source);

    public static string GetAllGeneratedSource(string source) => Runner.Run(source).AllGeneratedText;

    public static IReadOnlyList<string> GetProblemIds(string source) =>
        [.. Runner.GetProblems(source).Select(static x => x.Id)];

    public static IReadOnlyList<string> GetProblemIdsWithoutImplementationOutput(string source) =>
        [.. Runner.WithDisabledOutputs(IncrementalGeneratorOutputKind.Implementation).GetProblems(source).Select(static x => x.Id)];

    public static IncrementalRunResult RunIncremental(string source, string addedSource) =>
        Runner.WithTracking().RunIncremental(source, addedSource);

    public static IncrementalRunResult RunIncrementalEdit(string source, string editedSource) =>
        Runner.WithTracking().RunIncrementalEdit(source, editedSource);
}
