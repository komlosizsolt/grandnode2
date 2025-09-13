using Grand.Domain.Localization;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual async Task InstallLanguages()
    {
        var language = new Language {
            Name = "English",
            LanguageCulture = "en-US",
            UniqueSeoCode = "en",
            FlagImageFileName = "us.png",
            Published = false,
            DisplayOrder = 2
        };

        var languagehu = new Language {
            Name = "Magyar",
            LanguageCulture = "hu-HU",
            UniqueSeoCode = "hu",
            FlagImageFileName = "hu.png",
            Published = true,
            DisplayOrder = 1
        };
        await _languageRepository.InsertAsync(language);
        await _languageRepository.InsertAsync(languagehu);
    }
}