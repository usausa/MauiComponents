namespace MauiComponents.Generator.Tests;

using System.Globalization;
using System.Reflection;

using Microsoft.CodeAnalysis;

public class RobustnessTests
{
    private const string Head =
        """

        namespace Test
        {
            using System;
            using System.Collections.Generic;
            using MauiComponents;

            public enum PopupId
            {
                Alert,
                Confirm
            }

            [Popup(PopupId.Alert)]
            public sealed class AlertPopup
            {
            }

        """;

    [Fact]
    public void IncompletePopupAttributeDoesNotStopGeneration()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                [Popup]
                public sealed class ConfirmPopup
                {
                }

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.DoesNotContain("CS8785", GeneratorTestHelper.GetProblemIds(source));
        Assert.Contains("typeof(global::Test.AlertPopup)", GeneratorTestHelper.GetAllGeneratedSource(source), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("public static partial class Outer", "public static partial class PopupRegistry", "public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();")]
    [InlineData("public static partial class Outer", "public partial record PopupRegistry", "public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();")]
    [InlineData("public static partial class Outer", "internal static partial class PopupRegistry", "internal static partial IEnumerable<KeyValuePair<PopupId, Type?>> ListPopups();")]
    public void ImplementationRepeatsDeclaration(string outer, string host, string method)
    {
        var source = GeneratorTestHelper.Attributes + Head + $$"""
                #nullable enable
                {{outer}}
                {
                    {{host}}
                    {
                        [PopupSource]
                        {{method}}
                    }
                }
            }
            """;

        Assert.Empty(GeneratorTestHelper.GetProblemIds(source));
    }

    [Theory]
    [InlineData("public static class Outer { public static partial class PopupRegistry {", "} }")]
    [InlineData("file static partial class PopupRegistry {", "}")]
    [InlineData("file static partial class Outer { public static partial class PopupRegistry {", "} }")]
    public void Mc0001TypeThatCannotBeExtendedEmitsDiagnostic(string open, string close)
    {
        var source = GeneratorTestHelper.Attributes + Head + open + """

                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();

            """ + close + "}";

        Assert.Equal(["CS8795", "MC0001"], GeneratorTestHelper.GetProblemIds(source).Order());
    }

    [Fact]
    public void ErrorGeneratesThrowingImplementation()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups(int value);
                }
            }
            """;

        Assert.Equal(["MC0002"], GeneratorTestHelper.GetProblemIds(source));
    }

    [Fact]
    public void ErrorsCannotBeSuppressed()
    {
        var descriptors = typeof(PopupGenerator).Assembly.GetType("MauiComponents.Generator.Diagnostics", throwOnError: true)!
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(static x => x.PropertyType == typeof(DiagnosticDescriptor))
            .Select(static x => (DiagnosticDescriptor)x.GetValue(null)!)
            .ToList();

        Assert.All(
            descriptors.Where(static x => x.DefaultSeverity == DiagnosticSeverity.Error),
            static x => Assert.Equal([WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler], x.CustomTags));
    }

    [Theory]
    [InlineData("public static class Outer { [Popup(PopupId.Confirm)] private sealed class ConfirmPopup { } }")]
    [InlineData("[Popup(PopupId.Confirm)] file sealed class ConfirmPopup { }")]
    [InlineData("file static class Outer { [Popup(PopupId.Confirm)] public sealed class ConfirmPopup { } }")]
    public void Mc0004PopupThatCannotBeReferredToEmitsDiagnostic(string popup)
    {
        var source = GeneratorTestHelper.Attributes + Head + popup + """

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.Equal(["MC0004"], GeneratorTestHelper.GetProblemIds(source));
    }

    [Fact]
    public void PopupOnTwoPartialDeclarationsIsRegisteredOnce()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                [Popup(PopupId.Confirm)]
                public sealed partial class ConfirmPopup
                {
                }

                [Popup(PopupId.Confirm)]
                public sealed partial class ConfirmPopup
                {
                }

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.Equal(2, GeneratorTestHelper.GetAllGeneratedSource(source).Split("typeof(global::Test.ConfirmPopup)").Length);
    }

    [Fact]
    public void ObsoletePopupCompilesWithoutWarning()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                [Obsolete]
                [Popup(PopupId.Confirm)]
                public sealed class ConfirmPopup
                {
                }

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.Empty(GeneratorTestHelper.GetProblemIds(source));
    }

    [Fact]
    public void Mc0007CaseOnlyMethodNamesGenerateTheFirstOnly()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();

                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> listPopups();
                }
            }
            """;

        var problems = GeneratorTestHelper.GetProblemIds(source);

        Assert.Contains("MC0007", problems);
        Assert.DoesNotContain("CS8785", problems);
    }

    [Theory]
    [InlineData("[Popup(PopupId.Confirm)] public sealed class ConfirmPopup<T> { }")]
    [InlineData("public static class Outer<T> { [Popup(PopupId.Confirm)] public sealed class ConfirmPopup { } }")]
    public void Mc0005GenericPopupEmitsDiagnostic(string popup)
    {
        var source = GeneratorTestHelper.Attributes + Head + popup + """

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.Equal(["MC0005"], GeneratorTestHelper.GetProblemIds(source));
        Assert.Contains("typeof(global::Test.AlertPopup)", GeneratorTestHelper.GetAllGeneratedSource(source), StringComparison.Ordinal);
    }

    [Fact]
    public void Mc0006DuplicatePopupIdEmitsDiagnostic()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                [Popup(PopupId.Confirm)]
                [Popup(PopupId.Alert)]
                public sealed class ConfirmPopup
                {
                }

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        var diagnostic = Assert.Single(GeneratorTestHelper.GetDiagnostics(source));

        Assert.Equal("MC0006", diagnostic.Id);
        Assert.Contains("id=[Test.PopupId.Alert], class=[Test.ConfirmPopup], other=[Test.AlertPopup]", diagnostic.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        Assert.Equal("ConfirmPopup", GetLocationText(diagnostic));
    }

    [Fact]
    public void Mc0008PopupIdTypeWithoutSourceEmitsDiagnostic()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                [Popup(1)]
                public sealed class ConfirmPopup
                {
                }

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        var diagnostic = Assert.Single(GeneratorTestHelper.GetDiagnosticsAll(source));

        Assert.Equal("MC0008", diagnostic.Id);
        Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Contains("class=[Test.ConfirmPopup], type=[int]", diagnostic.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        Assert.Equal("ConfirmPopup", GetLocationText(diagnostic));
    }

    private static string GetLocationText(Diagnostic diagnostic) =>
        diagnostic.Location.SourceTree!.ToString().Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length);

    [Theory]
    [InlineData("[Popup(PopupId.Confirm)] public abstract class ConfirmPopup { }")]
    [InlineData("[Popup(PopupId.Confirm)] [Popup(PopupId.Confirm)] public sealed class ConfirmPopup { }")]
    [InlineData("[Popup(1)] public sealed class ConfirmPopup { } public static partial class IdRegistry { [PopupSource] public static partial IEnumerable<KeyValuePair<int, Type>> ListPopups(); }")]
    public void ValidPopupEmitsNoDiagnostic(string popup)
    {
        var source = GeneratorTestHelper.Attributes + Head + popup + """

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.Empty(GeneratorTestHelper.GetProblemIds(source));
    }

    [Theory]
    [InlineData("")]
    [InlineData("public static partial class IdRegistry { [PopupSource] public static partial IEnumerable<KeyValuePair<int, Type>> ListPopups(); }")]
    public void PopupIdWithoutSourceIsNotCheckedForDuplicates(string registry)
    {
        var source = GeneratorTestHelper.Attributes + Head + registry + """

                [Popup(PopupId.Alert)]
                public sealed class ConfirmPopup
                {
                }
            }
            """;

        Assert.DoesNotContain("MC0006", GeneratorTestHelper.GetProblemIds(source));
        Assert.Equal(registry.Length > 0, GeneratorTestHelper.GetProblemIds(source).Contains("MC0008"));
    }

    [Fact]
    public void InvalidSourceHidesPopupIdTypeDiagnostic()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<int, Type>> ListIds();

                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups(int value);
                }
            }
            """;

        Assert.Equal(["MC0002"], GeneratorTestHelper.GetProblemIds(source));
    }

    [Fact]
    public void UndefinedPopupIdEmitsNoDiagnostic()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                [Popup(PopupId.Missing)]
                public sealed class ConfirmPopup
                {
                }

                [Popup(PopupId.Missing)]
                public sealed class SelectPopup
                {
                }

                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.Equal(["CS0117"], GeneratorTestHelper.GetProblemIds(source).Distinct());
    }

    // ------------------------------------------------------------
    // Output
    // ------------------------------------------------------------

    [Fact]
    public void UserCodeCompilesWithoutImplementationOutput()
    {
        var source = GeneratorTestHelper.Attributes + Head + """
                public static partial class PopupRegistry
                {
                    [PopupSource]
                    public static partial IEnumerable<KeyValuePair<PopupId, Type>> ListPopups();
                }
            }
            """;

        Assert.Empty(GeneratorTestHelper.GetProblemIdsWithoutImplementationOutput(source));
    }
}
