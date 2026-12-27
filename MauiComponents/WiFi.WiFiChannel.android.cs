namespace MauiComponents;

internal static class WiFiChannel
{
    public static int FromFrequency(int frequency) => frequency switch
    {
        2484 => 14,
        >= 2412 and <= 2472 => (frequency - 2407) / 5,
        5935 => 2,
        >= 5955 and <= 7115 => (frequency - 5950) / 5,
        >= 5160 and <= 5885 => (frequency - 5000) / 5,
        _ => 0
    };
}
