using Grand.Domain.Directory;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual Task InstallCurrencies()
    {
        var currencies = new List<Currency> {
            new() {
                Name = "Forint",
                CurrencyCode = "HUF",
                Rate = 1,
                DisplayLocale = "hu-HU",
                CustomFormatting = "",
                NumberDecimal = 2,
                Published = true,
                DisplayOrder = 1,
                RoundingTypeId = RoundingType.Rounding001,
                MidpointRoundId = MidpointRounding.ToEven
            },
            new() {
                Name = "Euró",
                CurrencyCode = "EUR",
                Rate = 0.0026,
                DisplayLocale = "",
                CustomFormatting = $"{"\u20ac"}0.00",
                NumberDecimal = 2,
                Published = false,
                DisplayOrder = 2,
                RoundingTypeId = RoundingType.Rounding001,
                MidpointRoundId = MidpointRounding.AwayFromZero
            },
            new() {
                Name = "USA Dollár",
                CurrencyCode = "USD",
                Rate = 0.0028,
                DisplayLocale = "en-US",
                CustomFormatting = "",
                NumberDecimal = 2,
                Published = false,
                DisplayOrder = 3,
                RoundingTypeId = RoundingType.Rounding001,
                MidpointRoundId = MidpointRounding.ToEven
            }
        };
        currencies.ForEach(x => _currencyRepository.Insert(x));
        return Task.CompletedTask;
    }
}