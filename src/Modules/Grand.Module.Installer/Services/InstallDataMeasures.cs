using Grand.Domain.Directory;

namespace Grand.Module.Installer.Services;

public partial class InstallationService
{
    protected virtual Task InstallMeasures()
    {
        var measureDimensions = new List<MeasureDimension> {
            new() {
                Name = "milliméter",
                SystemKeyword = "millimeter",
                Ratio = 0.1,
                DisplayOrder = 1
            },
            new() {
                Name = "centiméter",
                SystemKeyword = "centimeter",
                Ratio = 1,
                DisplayOrder = 2
            },
            new() {
                Name = "méter",
                SystemKeyword = "meter",
                Ratio = 100,
                DisplayOrder = 3
            },
            new() {
                Name = "hüvelyk",
                SystemKeyword = "inch",
                Ratio = 0.393701,
                DisplayOrder = 4
            },
            new() {
                Name = "láb",
                SystemKeyword = "feet",
                Ratio = 0.0328084,
                DisplayOrder = 5
            }
        };

        measureDimensions.ForEach(x => _measureDimensionRepository.Insert(x));

        var measureWeights = new List<MeasureWeight> {
            new() {
                Name = "gramm",
                SystemKeyword = "gramm",
                Ratio = 0.001,
                DisplayOrder = 1
            },
            new() {
                Name = "dekagramm",
                SystemKeyword = "dekagramm",
                Ratio = 0.01,
                DisplayOrder = 2
            },
            new() {
                Name = "kilogramm",
                SystemKeyword = "kilogramm",
                Ratio = 1,
                DisplayOrder = 3
            },
            new() {
                Name = "mázsa",
                SystemKeyword = "mazsa",
                Ratio = 100,
                DisplayOrder = 4
            },
            new() {
                Name = "tonna",
                SystemKeyword = "tonna",
                Ratio = 1000,
                DisplayOrder = 5
            }
        };

        measureWeights.ForEach(x => _measureWeightRepository.Insert(x));

        var measureUnits = new List<MeasureUnit> {
            new() {
                Name = "darab",
                DisplayOrder = 1
            },
            new() {
                Name = "pár",
                DisplayOrder = 2
            },
            new() {
                Name = "szett",
                DisplayOrder = 3
            }
        };
        measureUnits.ForEach(x => _measureUnitRepository.Insert(x));
        return Task.CompletedTask;
    }
}