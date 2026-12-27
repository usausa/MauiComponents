namespace MauiComponents.Generator.Models;

using SourceGenerateHelper;

internal sealed record PopupIdTarget(
    EquatableArray<PopupIdModel> Popups,
    LocationInfo? Location);
