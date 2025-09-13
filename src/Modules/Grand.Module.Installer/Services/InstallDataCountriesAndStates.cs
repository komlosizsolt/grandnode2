using Grand.Domain.Directory;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual async Task InstallCountriesAndStates()
    {
        // Csak európai országok magyarul
        var cPoland = new Country {
            Name = "Lengyelország",
            AllowsBilling = true,
            AllowsShipping = true,
            TwoLetterIsoCode = "PL",
            ThreeLetterIsoCode = "POL",
            NumericIsoCode = 616,
            SubjectToVat = true,
            DisplayOrder = 14,
            Published = false
        };
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 0,
            Name = "dolnośląskie",
            Published = false,
            Abbreviation = "DŚ"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 1,
            Name = "kujawsko-pomorskie",
            Published = false,
            Abbreviation = "KP"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 2,
            Name = "lubelskie",
            Published = false,
            Abbreviation = "LB"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 3,
            Name = "lubuskie",
            Published = false,
            Abbreviation = "LS"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 4,
            Name = "łódzkie",
            Published = false,
            Abbreviation = "ŁD"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 5,
            Name = "małopolskie",
            Published = false,
            Abbreviation = "MP"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 6,
            Name = "mazowieckie",
            Published = false,
            Abbreviation = "MZ"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 7,
            Name = "opolskie",
            Published = false,
            Abbreviation = "OP"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 8,
            Name = "podkarpackie",
            Published = false,
            Abbreviation = "PK"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 9,
            Name = "podlaskie",
            Published = false,
            Abbreviation = "PL"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 10,
            Name = "pomorskie",
            Published = false,
            Abbreviation = "PM"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 11,
            Name = "śląskie",
            Published = false,
            Abbreviation = "ŚL"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 12,
            Name = "świętokrzyskie",
            Published = false,
            Abbreviation = "ŚK"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 13,
            Name = "warmińsko-mazurskie",
            Published = false,
            Abbreviation = "WM"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 14,
            Name = "wielkopolskie",
            Published = false,
            Abbreviation = "WP"
        });
        cPoland.StateProvinces.Add(new StateProvince {
            DisplayOrder = 15,
            Name = "zachodniopomorskie",
            Published = false,
            Abbreviation = "ZP"
        });
        await _countryRepository.InsertAsync(cPoland);

        var europeanCountries = new List<Country> {
            new() {
                Name = "Ausztria",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "AT",
                ThreeLetterIsoCode = "AUT",
                NumericIsoCode = 40,
                SubjectToVat = true,
                DisplayOrder = 2,
                Published = false
            },
            new() {
                Name = "Belgium",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "BE",
                ThreeLetterIsoCode = "BEL",
                NumericIsoCode = 56,
                SubjectToVat = true,
                DisplayOrder = 3,
                Published = false
            },
            new() {
                Name = "Bulgária",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "BG",
                ThreeLetterIsoCode = "BGR",
                NumericIsoCode = 100,
                SubjectToVat = true,
                DisplayOrder = 4,
                Published = false
            },
            new() {
                Name = "Horvátország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "HR",
                ThreeLetterIsoCode = "HRV",
                NumericIsoCode = 191,
                SubjectToVat = true,
                DisplayOrder = 5,
                Published = false
            },
            new() {
                Name = "Ciprus",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "CY",
                ThreeLetterIsoCode = "CYP",
                NumericIsoCode = 196,
                SubjectToVat = true,
                DisplayOrder = 6,
                Published = false
            },
            new() {
                Name = "Csehország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "CZ",
                ThreeLetterIsoCode = "CZE",
                NumericIsoCode = 203,
                SubjectToVat = true,
                DisplayOrder = 7,
                Published = false
            },
            new() {
                Name = "Dánia",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "DK",
                ThreeLetterIsoCode = "DNK",
                NumericIsoCode = 208,
                SubjectToVat = true,
                DisplayOrder = 8,
                Published = false
            },
            new() {
                Name = "Észtország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "EE",
                ThreeLetterIsoCode = "EST",
                NumericIsoCode = 233,
                SubjectToVat = true,
                DisplayOrder = 9,
                Published = false
            },
            new() {
                Name = "Finnország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "FI",
                ThreeLetterIsoCode = "FIN",
                NumericIsoCode = 246,
                SubjectToVat = true,
                DisplayOrder = 10,
                Published = false
            },
            new() {
                Name = "Franciaország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "FR",
                ThreeLetterIsoCode = "FRA",
                NumericIsoCode = 250,
                SubjectToVat = true,
                DisplayOrder = 11,
                Published = false
            },
            new() {
                Name = "Németország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "DE",
                ThreeLetterIsoCode = "DEU",
                NumericIsoCode = 276,
                SubjectToVat = true,
                DisplayOrder = 12,
                Published = false
            },
            new() {
                Name = "Görögország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "GR",
                ThreeLetterIsoCode = "GRC",
                NumericIsoCode = 300,
                SubjectToVat = true,
                DisplayOrder = 13,
                Published = false
            },
            new() {
                Name = "Magyarország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "HU",
                ThreeLetterIsoCode = "HUN",
                NumericIsoCode = 348,
                SubjectToVat = true,
                DisplayOrder = 1,
                Published = true
            },
            new() {
                Name = "Írország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "IE",
                ThreeLetterIsoCode = "IRL",
                NumericIsoCode = 372,
                SubjectToVat = true,
                DisplayOrder = 15,
                Published = false
            },
            new() {
                Name = "Olaszország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "IT",
                ThreeLetterIsoCode = "ITA",
                NumericIsoCode = 380,
                SubjectToVat = true,
                DisplayOrder = 16,
                Published = false
            },
            new() {
                Name = "Lettország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "LV",
                ThreeLetterIsoCode = "LVA",
                NumericIsoCode = 428,
                SubjectToVat = true,
                DisplayOrder = 17,
                Published = false
            },
            new() {
                Name = "Litvánia",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "LT",
                ThreeLetterIsoCode = "LTU",
                NumericIsoCode = 440,
                SubjectToVat = true,
                DisplayOrder = 18,
                Published = false
            },
            new() {
                Name = "Luxemburg",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "LU",
                ThreeLetterIsoCode = "LUX",
                NumericIsoCode = 442,
                SubjectToVat = true,
                DisplayOrder = 19,
                Published = false
            },
            new() {
                Name = "Málta",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "MT",
                ThreeLetterIsoCode = "MLT",
                NumericIsoCode = 470,
                SubjectToVat = true,
                DisplayOrder = 20,
                Published = false
            },
            new() {
                Name = "Hollandia",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "NL",
                ThreeLetterIsoCode = "NLD",
                NumericIsoCode = 528,
                SubjectToVat = true,
                DisplayOrder = 21,
                Published = false
            },
            new() {
                Name = "Portugália",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "PT",
                ThreeLetterIsoCode = "PRT",
                NumericIsoCode = 620,
                SubjectToVat = true,
                DisplayOrder = 22,
                Published = false
            },
            new() {
                Name = "Románia",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "RO",
                ThreeLetterIsoCode = "ROM",
                NumericIsoCode = 642,
                SubjectToVat = true,
                DisplayOrder = 23,
                Published = false
            },
            new() {
                Name = "Szlovákia",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "SK",
                ThreeLetterIsoCode = "SVK",
                NumericIsoCode = 703,
                SubjectToVat = true,
                DisplayOrder = 24,
                Published = false
            },
            new() {
                Name = "Szlovénia",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "SI",
                ThreeLetterIsoCode = "SVN",
                NumericIsoCode = 705,
                SubjectToVat = true,
                DisplayOrder = 25,
                Published = false
            },
            new() {
                Name = "Spanyolország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "ES",
                ThreeLetterIsoCode = "ESP",
                NumericIsoCode = 724,
                SubjectToVat = true,
                DisplayOrder = 26,
                Published = false
            },
            new() {
                Name = "Svédország",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "SE",
                ThreeLetterIsoCode = "SWE",
                NumericIsoCode = 752,
                SubjectToVat = true,
                DisplayOrder = 27,
                Published = false
            },
            new() {
                Name = "Egyesült Királyság",
                AllowsBilling = true,
                AllowsShipping = true,
                TwoLetterIsoCode = "GB",
                ThreeLetterIsoCode = "GBR",
                NumericIsoCode = 826,
                SubjectToVat = false,
                DisplayOrder = 28,
                Published = false
            },
            // További európai országokat szükség esetén hozzá lehet adni
        };
        europeanCountries.ForEach(x => _countryRepository.Insert(x));
    }
}