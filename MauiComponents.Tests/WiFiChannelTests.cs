namespace MauiComponents.Tests;

public sealed class WiFiChannelTests
{
    [Theory]
    [InlineData(2412, 1)]
    [InlineData(2472, 13)]
    [InlineData(2484, 14)]
    [InlineData(5160, 32)]
    [InlineData(5170, 34)]
    [InlineData(5180, 36)]
    [InlineData(5885, 177)]
    [InlineData(5935, 2)]
    [InlineData(5955, 1)]
    [InlineData(5975, 5)]
    [InlineData(7115, 233)]
    public void FromFrequencyReturnsChannelNumber(int frequency, int expected) =>
        Assert.Equal(expected, WiFiChannel.FromFrequency(frequency));

    [Theory]
    [InlineData(0)]
    [InlineData(5150)]
    [InlineData(5890)]
    [InlineData(5940)]
    [InlineData(5950)]
    [InlineData(7120)]
    [InlineData(58320)]
    public void FromFrequencyOutsideBandsReturnsZero(int frequency) =>
        Assert.Equal(0, WiFiChannel.FromFrequency(frequency));
}
