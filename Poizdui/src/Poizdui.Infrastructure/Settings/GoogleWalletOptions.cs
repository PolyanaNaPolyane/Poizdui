namespace Poizdui.Infrastructure.Settings;

public sealed class GoogleWalletOptions
{
    public const string SectionName = "GoogleWallet";

    public string IssuerId { get; init; } = string.Empty;
    public string ClassId { get; init; } = string.Empty;
    public string ServiceAccountEmail { get; init; } = string.Empty;
    public string ServiceAccountPrivateKey { get; init; } = string.Empty;
    public string LogoUrl { get; init; } = string.Empty;
    public string[] Origins { get; init; } = [];
}