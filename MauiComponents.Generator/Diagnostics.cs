namespace MauiComponents.Generator;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal static class Diagnostics
{
    public static DiagnosticDescriptor InvalidMethodDefinition { get; } = new(
        id: "MC0001",
        title: "Invalid method definition",
        messageFormat: "[PopupSource] method must be static partial without an implementation, in types that are all partial and not file-local. method=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor InvalidMethodParameter { get; } = new(
        id: "MC0002",
        title: "Invalid method parameter",
        messageFormat: "[PopupSource] method must not have parameters. method=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor InvalidMethodReturnType { get; } = new(
        id: "MC0003",
        title: "Invalid method return type",
        messageFormat: "[PopupSource] return type must be IEnumerable<KeyValuePair<TId, Type>>. method=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor InvalidPopupClass { get; } = new(
        id: "MC0004",
        title: "Popup class cannot be referred to",
        messageFormat: "[Popup] class must not be file-local or nested in a private or protected type, and is not registered. class=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor HintNameCollision { get; } = new(
        id: "MC0005",
        title: "Name differs only in case",
        messageFormat: "[PopupSource] method or type name differs only in case from another one, and its source is not generated. method=[{0}], other=[{1}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor GenericPopupClass { get; } = new(
        id: "MC0006",
        title: "Popup class is generic",
        messageFormat: "[Popup] class must not be generic or nested in a generic type, and is not registered. class=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor DuplicatePopupId { get; } = new(
        id: "MC0007",
        title: "Popup id is duplicated",
        messageFormat: "[Popup] id is already used by another class. id=[{0}], class=[{1}], other=[{2}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor UnmatchedPopupIdType { get; } = new(
        id: "MC0008",
        title: "Popup id type does not match",
        messageFormat: "[Popup] id type does not match any [PopupSource] method, and the class is not registered. class=[{0}], type=[{1}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);
}
