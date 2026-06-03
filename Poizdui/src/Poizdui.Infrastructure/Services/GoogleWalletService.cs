using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Poizdui.Domain;
using Poizdui.Infrastructure.Interfaces;
using Poizdui.Infrastructure.Settings;

namespace Poizdui.Infrastructure.Services;

public sealed class GoogleWalletService : IGoogleWalletService
{
    private readonly GoogleWalletOptions _options;

    public GoogleWalletService(IOptions<GoogleWalletOptions> options)
    {
        var opt = options.Value;
        ArgumentException.ThrowIfNullOrEmpty(opt.IssuerId, "GoogleWallet:IssuerId");
        ArgumentException.ThrowIfNullOrEmpty(opt.ServiceAccountEmail, "GoogleWallet:ServiceAccountEmail");
        ArgumentException.ThrowIfNullOrEmpty(opt.ServiceAccountPrivateKey, "GoogleWallet:ServiceAccountPrivateKey");
        ArgumentException.ThrowIfNullOrEmpty(opt.LogoUrl, "GoogleWallet:LogoUrl");
        _options = opt;
    }

    public ServiceResult<string> GenerateSaveUrl(UserTicket ticket)
    {
        var classUniqueId = $"{_options.IssuerId}.{_options.ClassId}";
        var objectUniqueId = $"{_options.IssuerId}.ticket_{ticket.Id:N}";

        var transitClass = new
        {
            id = classUniqueId,
            issuerName = "Poizdui",
            reviewStatus = "UNDER_REVIEW",
            transitType = "RAIL",
            logo = new
            {
                sourceUri = new { uri = _options.LogoUrl },
            },
        };

        var transitObject = new
        {
            id = objectUniqueId,
            classId = classUniqueId,
            tripType = "ONE_WAY",
            ticketStatus = "ACTIVE",
            passengerType = "SINGLE_PASSENGER",
            state = "ACTIVE",
            hexBackgroundColor = "#2c3e50",
            ticketLegs = new[]
            {
                new
                {
                    originName = new { defaultValue = new { language = "uk", value = ticket.From } },
                    originStationCode = ticket.From,
                    destinationName = new { defaultValue = new { language = "uk", value = ticket.To } },
                    destinationStationCode = ticket.To,
                    departureDateTime = ticket.DepartureAt.ToString("yyyy-MM-ddTHH:mm:ss"),
                    arrivalDateTime = ticket.ArrivalAt.ToString("yyyy-MM-ddTHH:mm:ss"),
                    fareName = new { defaultValue = new { language = "uk", value = "Залізниця" } },
                    ticketSeat = new
                    {
                        vehicleNumber = ticket.TrainName,
                        seatNumber = ticket.SeatNumber.ToString(),
                        seatClass = "ECONOMY",
                    },
                },
            },
            barcode = new
            {
                type = "QR_CODE",
                value = ticket.QrPayload,
                alternateText = string.Empty,
            },
            textModulesData = new[]
            {
                new { header = "Вагон", body = ticket.WagonNumber.ToString() },
                new { header = "Місце", body = ticket.SeatNumber.ToString() },
                new { header = "Маршрут №", body = ticket.RouteNumber },
                new { header = "Ціна", body = $"{ticket.Price}₴" },
            },
        };

        var iat = (long)(DateTime.UtcNow - DateTime.UnixEpoch).TotalSeconds;

        try
        {
            var jwt = SignJwt(iat, new
            {
                transitClasses = new[] { transitClass },
                transitObjects = new[] { transitObject },
            });
            return ServiceResult<string>.Success($"https://pay.google.com/gp/v/save/{jwt}");
        }
        catch (Exception ex)
        {
            return ServiceResult<string>.BadRequest($"Failed to sign Google Wallet JWT: {ex.Message}");
        }
    }

    private string SignJwt(long iat, object walletPayload)
    {
        using var rsa = RSA.Create();
        rsa.ImportFromPem(
            _options.ServiceAccountPrivateKey
                .Replace(@"\n", "\n")
                .Replace(@"\r", "")
                .AsSpan());

        var credentials = new SigningCredentials(
            new RsaSecurityKey(rsa),
            SecurityAlgorithms.RsaSha256);

        var serializerOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                ["iss"] = _options.ServiceAccountEmail,
                ["aud"] = "google",
                ["typ"] = "savetowallet",
                ["iat"] = iat,
                ["origins"] = JsonSerializer.SerializeToElement(_options.Origins),
                ["payload"] = JsonSerializer.SerializeToElement(walletPayload, serializerOptions),
            },
            SigningCredentials = credentials,
        });
    }
}